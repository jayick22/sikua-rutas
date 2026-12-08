using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
using NetTopologySuite.Geometries;
using NetTopologySuite.Operation.Valid;
using Npgsql;
using Microsoft.Extensions.Options;
using SikuaRutas.Api.Infraestructura.Persistencia;
using SikuaRutas.Api.Modulos.Segmentos.Contratos;
using SikuaRutas.Api.Modulos.Segmentos.Configuracion;
using SikuaRutas.Api.Modulos.Segmentos.Dominio;

namespace SikuaRutas.Api.Modulos.Segmentos.Servicios;

public sealed class SegmentoServicio(SikuaRutasDbContext db, IOptions<ValoresControladosSegmento> valoresConfigurados)
{
    private static readonly GeometryFactory FactoríaGeográfica = new(new PrecisionModel(), 4326);
    private readonly ValoresControladosSegmento valores = valoresConfigurados.Value;

    public async Task<IReadOnlyList<SegmentoRespuesta>> ListarAsync(CancellationToken cancellationToken = default)
    {
        var segmentos = await db.Segmentos.AsNoTracking().OrderBy(s => s.IdSegmento).ToListAsync(cancellationToken);
        return segmentos.Select(CrearRespuesta).ToList();
    }

    public async Task<SegmentoRespuesta?> ObtenerPorIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var segmento = await db.Segmentos.AsNoTracking().SingleOrDefaultAsync(s => s.IdSegmento == id, cancellationToken);
        return segmento is null ? null : CrearRespuesta(segmento);
    }

    public async Task<SegmentoRespuesta> CrearAsync(CrearSegmentoSolicitud solicitud, CancellationToken cancellationToken = default)
    {
        ValidarSolicitud(solicitud, valores);
        var extremos = await ObtenerComunidadesActivasAsync(solicitud.ComunidadA, solicitud.ComunidadB, cancellationToken);
        var segmento = CrearEntidad(solicitud, extremos.A, extremos.B);
        db.Segmentos.Add(segmento);
        try { await db.SaveChangesAsync(cancellationToken); }
        catch (DbUpdateException ex) when (EsDuplicadoActivo(ex)) { throw new ValidationException("Ya existe un segmento activo para este par de comunidades."); }
        return CrearRespuesta(segmento);
    }

    public async Task<SegmentoRespuesta?> ActualizarAsync(int id, CrearSegmentoSolicitud solicitud, CancellationToken cancellationToken = default)
    {
        ValidarSolicitud(solicitud, valores);
        var segmento = await db.Segmentos.SingleOrDefaultAsync(s => s.IdSegmento == id, cancellationToken);
        if (segmento is null) return null;
        var extremos = await ObtenerComunidadesActivasAsync(solicitud.ComunidadA, solicitud.ComunidadB, cancellationToken);
        segmento.ComunidadAId = extremos.A;
        segmento.ComunidadBId = extremos.B;
        AplicarSolicitud(segmento, solicitud);
        segmento.FechaActualizacion = DateTime.UtcNow;
        try { await db.SaveChangesAsync(cancellationToken); }
        catch (DbUpdateException ex) when (EsDuplicadoActivo(ex)) { throw new ValidationException("Ya existe un segmento activo para este par de comunidades."); }
        return CrearRespuesta(segmento);
    }

    public async Task<bool> DesactivarAsync(int id, CancellationToken cancellationToken = default)
    {
        var segmento = await db.Segmentos.SingleOrDefaultAsync(s => s.IdSegmento == id, cancellationToken);
        if (segmento is null) return false;
        if (!segmento.Activo) return true;
        var rutasActivas = await db.RutaSegmentos.AsNoTracking().Where(rs => rs.IdSegmento == id && rs.Ruta.Activa).Select(rs => rs.IdRuta).Distinct().ToArrayAsync(cancellationToken);
        if (rutasActivas.Length > 0) throw new ValidationException($"No se puede desactivar el segmento porque lo utilizan las rutas activas: {string.Join(", ", rutasActivas)}.");
        segmento.Activo = false;
        segmento.FechaActualizacion = DateTime.UtcNow;
        await db.SaveChangesAsync(cancellationToken);
        return true;
    }

    private async Task<(int A, int B)> ObtenerComunidadesActivasAsync(int comunidadA, int comunidadB, CancellationToken cancellationToken)
    {
        var activas = await db.Comunidades.AsNoTracking().Where(c => c.Activa && (c.IdComunidad == comunidadA || c.IdComunidad == comunidadB)).Select(c => c.IdComunidad).ToListAsync(cancellationToken);
        if (!activas.Contains(comunidadA) || !activas.Contains(comunidadB)) throw new ValidationException("Las dos comunidades deben existir y estar activas.");
        return comunidadA < comunidadB ? (comunidadA, comunidadB) : (comunidadB, comunidadA);
    }

    private static void ValidarSolicitud(CrearSegmentoSolicitud solicitud, ValoresControladosSegmento valores)
    {
        if (solicitud.ComunidadA <= 0 || solicitud.ComunidadB <= 0) throw new ValidationException("Debe indicar las dos comunidades.");
        if (solicitud.ComunidadA == solicitud.ComunidadB) throw new ValidationException("Las comunidades de un segmento deben ser diferentes.");
        if (solicitud.DistanciaKm <= 0) throw new ValidationException("La distancia debe ser mayor que cero.");
        if (solicitud.DistanciaKm > 9999999.999m) throw new ValidationException("La distancia excede el máximo permitido (9999999.999 km).");
        if (string.IsNullOrWhiteSpace(solicitud.TipoCamino)) throw new ValidationException("El tipo de camino es obligatorio.");
        if (solicitud.MediosTransporte is null || solicitud.MediosTransporte.Length == 0 || solicitud.MediosTransporte.All(string.IsNullOrWhiteSpace)) throw new ValidationException("Debe indicar al menos un medio de transporte.");
        ValidarValor(solicitud.TipoCamino, valores.TiposCamino, "tipo de camino");
        foreach (var medio in solicitud.MediosTransporte.Where(v => !string.IsNullOrWhiteSpace(v))) ValidarValor(medio, valores.MediosTransporte, "medio de transporte");
        if (!string.IsNullOrWhiteSpace(solicitud.Dificultad)) ValidarValor(solicitud.Dificultad, valores.Dificultades, "dificultad");
        if (!string.IsNullOrWhiteSpace(solicitud.CondicionActual)) ValidarValor(solicitud.CondicionActual, valores.Condiciones, "condición");
        foreach (var caracteristica in (solicitud.Caracteristicas ?? []).Where(v => !string.IsNullOrWhiteSpace(v))) ValidarValor(caracteristica, valores.Caracteristicas, "característica");
        if (solicitud.FechaUltimaVerificacion is { Kind: not DateTimeKind.Utc }) throw new ValidationException("La fecha de verificación debe incluirse en UTC.");
        _ = CrearGeometria(solicitud.Geometria);
    }

    private static Segmento CrearEntidad(CrearSegmentoSolicitud solicitud, int comunidadA, int comunidadB)
    {
        var segmento = new Segmento { ComunidadAId = comunidadA, ComunidadBId = comunidadB, TipoCamino = solicitud.TipoCamino.Trim() };
        AplicarSolicitud(segmento, solicitud);
        return segmento;
    }

    private static void AplicarSolicitud(Segmento segmento, CrearSegmentoSolicitud solicitud)
    {
        segmento.DistanciaKm = solicitud.DistanciaKm;
        segmento.TipoCamino = solicitud.TipoCamino.Trim();
        segmento.MediosTransporte = solicitud.MediosTransporte.Where(v => !string.IsNullOrWhiteSpace(v)).Select(v => v.Trim()).Distinct(StringComparer.OrdinalIgnoreCase).ToArray();
        segmento.Dificultad = Normalizar(solicitud.Dificultad);
        segmento.CondicionActual = Normalizar(solicitud.CondicionActual);
        segmento.Caracteristicas = (solicitud.Caracteristicas ?? []).Where(v => !string.IsNullOrWhiteSpace(v)).Select(v => v.Trim()).Distinct(StringComparer.OrdinalIgnoreCase).ToArray();
        segmento.Observaciones = Normalizar(solicitud.Observaciones);
        segmento.FechaUltimaVerificacion = solicitud.FechaUltimaVerificacion;
        segmento.Geometria = CrearGeometria(solicitud.Geometria);
    }

    private static LineString? CrearGeometria(GeoJsonLineaSolicitud? geometria)
    {
        if (geometria is null) return null;
        if (!string.Equals(geometria.Type, "LineString", StringComparison.Ordinal) || geometria.Coordinates is null || geometria.Coordinates.Length < 2) throw new ValidationException("La geometría debe ser un GeoJSON LineString con al menos dos puntos.");
        var coordenadas = new Coordinate[geometria.Coordinates.Length];
        foreach (var (punto, indice) in geometria.Coordinates.Select((p, i) => (p, i)))
        {
            if (punto is null || punto.Length < 2 || !double.IsFinite(punto[0]) || !double.IsFinite(punto[1]) || punto[0] is < -180 or > 180 || punto[1] is < -90 or > 90) throw new ValidationException($"La coordenada {indice} de la geometría no es válida.");
            coordenadas[indice] = new Coordinate(punto[0], punto[1]);
        }
        var linea = FactoríaGeográfica.CreateLineString(coordenadas);
        if (!new IsValidOp(linea).IsValid) throw new ValidationException("La geometría LineString no es válida.");
        return linea;
    }

    private static SegmentoRespuesta CrearRespuesta(Segmento s) => new(s.IdSegmento, s.ComunidadAId, s.ComunidadBId, s.DistanciaKm, s.TipoCamino, s.MediosTransporte, s.Dificultad, s.CondicionActual, s.Caracteristicas, s.Observaciones, s.FechaUltimaVerificacion, s.Geometria is null ? null : new GeoJsonLineaSolicitud("LineString", s.Geometria.Coordinates.Select(c => new[] { c.X, c.Y }).ToArray()), s.Activo, s.FechaCreacion, s.FechaActualizacion);
    private static bool EsDuplicadoActivo(DbUpdateException ex) => ex.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation, ConstraintName: "ux_segmento_comunidades_activo" };
    private static void ValidarValor(string valor, IReadOnlyCollection<string> permitidos, string campo)
    {
        if (!permitidos.Contains(valor.Trim(), StringComparer.OrdinalIgnoreCase)) throw new ValidationException($"El valor '{valor.Trim()}' no está configurado para {campo}.");
    }
    private static string? Normalizar(string? valor) => string.IsNullOrWhiteSpace(valor) ? null : valor.Trim();
}
