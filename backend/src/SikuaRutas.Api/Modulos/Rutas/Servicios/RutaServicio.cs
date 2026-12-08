using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using SikuaRutas.Api.Infraestructura.Persistencia;
using SikuaRutas.Api.Modulos.Rutas.Contratos;
using SikuaRutas.Api.Modulos.Rutas.Dominio;
using SikuaRutas.Api.Modulos.Segmentos.Contratos;
using SikuaRutas.Api.Modulos.Segmentos.Dominio;

namespace SikuaRutas.Api.Modulos.Rutas.Servicios;

public sealed class RutaServicio(SikuaRutasDbContext db)
{
    public async Task<IReadOnlyList<RutaRespuesta>> ListarAsync(CancellationToken cancellationToken = default)
    {
        var rutas = await db.Rutas.AsNoTracking().Include(r => r.Segmentos).ThenInclude(rs => rs.Segmento).OrderBy(r => r.IdRuta).ToListAsync(cancellationToken);
        return await CrearRespuestasAsync(rutas, cancellationToken);
    }

    public async Task<RutaRespuesta?> ObtenerPorIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var ruta = await db.Rutas.AsNoTracking().Include(r => r.Segmentos).ThenInclude(rs => rs.Segmento).SingleOrDefaultAsync(r => r.IdRuta == id, cancellationToken);
        if (ruta is null) return null;
        return (await CrearRespuestasAsync([ruta], cancellationToken)).Single();
    }

    public async Task<IReadOnlyList<RutaRespuesta>> BuscarAsync(int origen, int destino, CancellationToken cancellationToken = default)
    {
        var rutas = await db.Rutas.AsNoTracking().Include(r => r.Segmentos).ThenInclude(rs => rs.Segmento).Where(r => r.Activa && r.ComunidadOrigenId == origen && r.ComunidadDestinoId == destino).OrderByDescending(r => r.EsPrincipal).ThenBy(r => r.IdRuta).ToListAsync(cancellationToken);
        return await CrearRespuestasAsync(rutas, cancellationToken);
    }

    public async Task<RutaRespuesta> CrearAsync(CrearRutaSolicitud solicitud, CancellationToken cancellationToken = default)
    {
        var planes = await ValidarYPrepararAsync(solicitud, cancellationToken);
        await ValidarPrincipalAsync(solicitud, null, solicitud.Activa ?? true, cancellationToken);
        var ahora = DateTime.UtcNow;
        var ruta = new Ruta
        {
            ComunidadOrigenId = solicitud.ComunidadOrigen,
            ComunidadDestinoId = solicitud.ComunidadDestino,
            NombrePersonalizado = Normalizar(solicitud.NombrePersonalizado),
            Descripcion = Normalizar(solicitud.Descripcion),
            Observaciones = Normalizar(solicitud.Observaciones),
            EsPrincipal = solicitud.EsPrincipal,
            Activa = solicitud.Activa ?? true,
            FechaCreacion = ahora,
            FechaActualizacion = ahora
        };
        ruta.Segmentos = planes.Select(p => new RutaSegmento { Orden = p.Solicitud.Orden, IdSegmento = p.Segmento.IdSegmento, Sentido = p.Solicitud.Sentido, Segmento = p.Segmento, Ruta = ruta }).ToList();
        db.Rutas.Add(ruta);
        try { await db.SaveChangesAsync(cancellationToken); }
        catch (DbUpdateException ex) when (EsPrincipalDuplicado(ex)) { throw new ValidationException("Ya existe una ruta principal activa para este origen y destino."); }
        return (await CrearRespuestasAsync([ruta], cancellationToken)).Single();
    }

    public async Task<RutaRespuesta?> ActualizarAsync(int id, CrearRutaSolicitud solicitud, CancellationToken cancellationToken = default)
    {
        var ruta = await db.Rutas.Include(r => r.Segmentos).ThenInclude(rs => rs.Segmento).SingleOrDefaultAsync(r => r.IdRuta == id, cancellationToken);
        if (ruta is null) return null;
        var planes = await ValidarYPrepararAsync(solicitud, cancellationToken);
        await ValidarPrincipalAsync(solicitud, id, solicitud.Activa ?? ruta.Activa, cancellationToken);
        ruta.ComunidadOrigenId = solicitud.ComunidadOrigen;
        ruta.ComunidadDestinoId = solicitud.ComunidadDestino;
        ruta.NombrePersonalizado = Normalizar(solicitud.NombrePersonalizado);
        ruta.Descripcion = Normalizar(solicitud.Descripcion);
        ruta.Observaciones = Normalizar(solicitud.Observaciones);
        ruta.EsPrincipal = solicitud.EsPrincipal;
        ruta.Activa = solicitud.Activa ?? ruta.Activa;
        ruta.FechaActualizacion = DateTime.UtcNow;
        ReemplazarSegmentos(ruta, planes);
        try { await db.SaveChangesAsync(cancellationToken); }
        catch (DbUpdateException ex) when (EsPrincipalDuplicado(ex)) { throw new ValidationException("Ya existe una ruta principal activa para este origen y destino."); }
        return (await CrearRespuestasAsync([ruta], cancellationToken)).Single();
    }

    public async Task<bool> DesactivarAsync(int id, CancellationToken cancellationToken = default)
    {
        var ruta = await db.Rutas.SingleOrDefaultAsync(r => r.IdRuta == id, cancellationToken);
        if (ruta is null) return false;
        if (!ruta.Activa) return true;
        ruta.Activa = false;
        ruta.FechaActualizacion = DateTime.UtcNow;
        await db.SaveChangesAsync(cancellationToken);
        return true;
    }

    private async Task<IReadOnlyList<PlanSegmento>> ValidarYPrepararAsync(CrearRutaSolicitud solicitud, CancellationToken cancellationToken)
    {
        if (solicitud.ComunidadOrigen <= 0 || solicitud.ComunidadDestino <= 0 || solicitud.ComunidadOrigen == solicitud.ComunidadDestino) throw new ValidationException("La ruta requiere dos comunidades distintas.");
        if (solicitud.Segmentos is null || solicitud.Segmentos.Length == 0) throw new ValidationException("La ruta debe contener al menos un segmento.");
        if (solicitud.Segmentos.Any(s => s is null || s.IdSegmento <= 0 || s.Orden <= 0)) throw new ValidationException("Cada segmento debe tener un id y un orden positivo.");
        if (solicitud.Segmentos.Select(s => s.Orden).Distinct().Count() != solicitud.Segmentos.Length) throw new ValidationException("El orden de los segmentos no puede repetirse.");
        if (solicitud.Segmentos.Select(s => s.IdSegmento).Distinct().Count() != solicitud.Segmentos.Length) throw new ValidationException("Un segmento no puede repetirse dentro de la misma ruta.");
        foreach (var tramo in solicitud.Segmentos)
            if (tramo.Sentido is not ("A_B" or "B_A")) throw new ValidationException("El sentido debe ser A_B o B_A.");

        var ids = solicitud.Segmentos.Select(s => s.IdSegmento).ToArray();
        var segmentos = await db.Segmentos.Where(s => ids.Contains(s.IdSegmento) && s.Activo).ToDictionaryAsync(s => s.IdSegmento, cancellationToken);
        if (segmentos.Count != ids.Length) throw new ValidationException("Todos los segmentos deben existir y estar activos.");
        var ordenados = solicitud.Segmentos.OrderBy(s => s.Orden).Select(s => new PlanSegmento(s, segmentos[s.IdSegmento])).ToArray();
        var comunidadActual = solicitud.ComunidadOrigen;
        var idsComunidades = new HashSet<int> { solicitud.ComunidadOrigen, solicitud.ComunidadDestino };
        foreach (var plan in ordenados)
        {
            var desde = plan.Solicitud.Sentido == "A_B" ? plan.Segmento.ComunidadAId : plan.Segmento.ComunidadBId;
            var hasta = plan.Solicitud.Sentido == "A_B" ? plan.Segmento.ComunidadBId : plan.Segmento.ComunidadAId;
            if (desde != comunidadActual) throw new ValidationException($"El segmento en orden {plan.Solicitud.Orden} no continúa desde la comunidad actual.");
            comunidadActual = hasta;
            idsComunidades.Add(desde);
            idsComunidades.Add(hasta);
        }
        if (comunidadActual != solicitud.ComunidadDestino) throw new ValidationException("El destino del último segmento no coincide con el destino de la ruta.");
        var activas = await db.Comunidades.AsNoTracking().Where(c => idsComunidades.Contains(c.IdComunidad) && c.Activa).Select(c => c.IdComunidad).ToListAsync(cancellationToken);
        if (activas.Count != idsComunidades.Count) throw new ValidationException("Todas las comunidades de la ruta deben existir y estar activas.");
        return ordenados;
    }

    private async Task ValidarPrincipalAsync(CrearRutaSolicitud solicitud, int? omitirId, bool activa, CancellationToken cancellationToken)
    {
        if (!solicitud.EsPrincipal || !activa) return;
        var consulta = db.Rutas.AsNoTracking().Where(r => r.Activa && r.EsPrincipal && r.ComunidadOrigenId == solicitud.ComunidadOrigen && r.ComunidadDestinoId == solicitud.ComunidadDestino);
        if (omitirId.HasValue) consulta = consulta.Where(r => r.IdRuta != omitirId.Value);
        if (await consulta.AnyAsync(cancellationToken)) throw new ValidationException("Ya existe una ruta principal activa para este origen y destino.");
    }

    private void ReemplazarSegmentos(Ruta ruta, IReadOnlyList<PlanSegmento> planes)
    {
        var actuales = ruta.Segmentos.ToDictionary(rs => rs.Orden);
        var ordenes = planes.Select(p => p.Solicitud.Orden).ToHashSet();
        foreach (var quitar in ruta.Segmentos.Where(rs => !ordenes.Contains(rs.Orden)).ToArray())
        {
            ruta.Segmentos.Remove(quitar);
            db.RutaSegmentos.Remove(quitar);
        }
        foreach (var plan in planes)
        {
            if (actuales.TryGetValue(plan.Solicitud.Orden, out var actual))
            {
                actual.IdSegmento = plan.Segmento.IdSegmento;
                actual.Segmento = plan.Segmento;
                actual.Sentido = plan.Solicitud.Sentido;
            }
            else ruta.Segmentos.Add(new RutaSegmento { Ruta = ruta, IdSegmento = plan.Segmento.IdSegmento, Segmento = plan.Segmento, Orden = plan.Solicitud.Orden, Sentido = plan.Solicitud.Sentido });
        }
    }

    private async Task<IReadOnlyList<RutaRespuesta>> CrearRespuestasAsync(IReadOnlyList<Ruta> rutas, CancellationToken cancellationToken)
    {
        if (rutas.Count == 0) return [];
        var ids = rutas.SelectMany(r => new[] { r.ComunidadOrigenId, r.ComunidadDestinoId }.Concat(r.Segmentos.SelectMany(rs => new[] { rs.Segmento.ComunidadAId, rs.Segmento.ComunidadBId }))).Distinct().ToArray();
        var nombres = await db.Comunidades.AsNoTracking().Where(c => ids.Contains(c.IdComunidad)).ToDictionaryAsync(c => c.IdComunidad, c => c.Nombre, cancellationToken);
        return rutas.Select(r => CrearRespuesta(r, nombres)).ToArray();
    }

    private static RutaRespuesta CrearRespuesta(Ruta r, IReadOnlyDictionary<int, string> nombres)
    {
        var tramos = r.Segmentos.OrderBy(rs => rs.Orden).Select(rs =>
        {
            var segmento = rs.Segmento;
            var origen = rs.Sentido == "A_B" ? segmento.ComunidadAId : segmento.ComunidadBId;
            var destino = rs.Sentido == "A_B" ? segmento.ComunidadBId : segmento.ComunidadAId;
            var geometria = segmento.Geometria is null ? null : new GeoJsonLineaSolicitud("LineString", segmento.Geometria.Coordinates.Select(c => new[] { c.X, c.Y }).ToArray());
            return new SegmentoEnRutaRespuesta(segmento.IdSegmento, rs.Orden, rs.Sentido, origen, nombres[origen], destino, nombres[destino], segmento.DistanciaKm, segmento.TipoCamino, segmento.MediosTransporte, segmento.Dificultad, segmento.CondicionActual, segmento.Caracteristicas, segmento.Observaciones, segmento.FechaUltimaVerificacion, geometria);
        }).ToArray();
        return new RutaRespuesta(r.IdRuta, r.ComunidadOrigenId, nombres[r.ComunidadOrigenId], r.ComunidadDestinoId, nombres[r.ComunidadDestinoId], r.NombrePersonalizado, r.Descripcion, r.Observaciones, r.EsPrincipal, r.Activa, tramos.Sum(t => t.DistanciaKm), r.FechaCreacion, r.FechaActualizacion, tramos);
    }

    private static bool EsPrincipalDuplicado(DbUpdateException ex) => ex.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation, ConstraintName: "ux_ruta_principal_activa_origen_destino" };
    private static string? Normalizar(string? valor) => string.IsNullOrWhiteSpace(valor) ? null : valor.Trim();
    private sealed record PlanSegmento(RutaSegmentoSolicitud Solicitud, Segmento Segmento);
}
