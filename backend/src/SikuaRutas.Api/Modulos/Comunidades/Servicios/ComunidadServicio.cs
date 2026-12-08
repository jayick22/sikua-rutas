using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
using NetTopologySuite.Geometries;
using SikuaRutas.Api.Infraestructura.Persistencia;
using SikuaRutas.Api.Modulos.Comunidades.Contratos;
using SikuaRutas.Api.Modulos.Comunidades.Dominio;


namespace SikuaRutas.Api.Modulos.Comunidades.Servicios;

public sealed class ComunidadServicio(SikuaRutasDbContext db)
{
    private static readonly GeometryFactory FactoríaGeográfica = new(new PrecisionModel(), 4326);
    public async Task<ComunidadRespuesta> CrearAsync(CrearComunidadSolicitud solicitud, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(solicitud.Nombre))
            throw new ValidationException("El nombre de la comunidad es obligatorio.");
        ValidarCoordenadas(solicitud);


        var ahora = DateTime.UtcNow;
        var comunidad = new Comunidad
        {
            Nombre = solicitud.Nombre.Trim(),
            NombreAlternativo = NormalizarOpcional(solicitud.NombreAlternativo),
            Descripcion = NormalizarOpcional(solicitud.Descripcion),
            Observaciones = NormalizarOpcional(solicitud.Observaciones),
            Activa = true,
            FechaCreacion = ahora,
            FechaActualizacion = ahora,
            Ubicacion = CrearUbicacion(solicitud),
        };

        db.Comunidades.Add(comunidad);
        await db.SaveChangesAsync(cancellationToken);

        return CrearRespuesta(comunidad);
    }

    public async Task<ComunidadRespuesta?> ObtenerPorIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var comunidad = await db.Comunidades.AsNoTracking()
     .SingleOrDefaultAsync(c => c.IdComunidad == id, cancellationToken);

        return comunidad is null ? null : CrearRespuesta(comunidad);
    }

    public async Task<IReadOnlyList<ComunidadRespuesta>> ListarAsync(CancellationToken cancellationToken = default)
    {
        var comunidades = await db.Comunidades.AsNoTracking()
     .OrderBy(c => c.Nombre)
     .ToListAsync(cancellationToken);

        return comunidades.Select(CrearRespuesta).ToList();
    }

    public async Task<ComunidadRespuesta?> ActualizarAsync(int id, CrearComunidadSolicitud solicitud, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(solicitud.Nombre))
            throw new ValidationException("El nombre de la comunidad es obligatorio.");
        ValidarCoordenadas(solicitud);
        var comunidad = await db.Comunidades.SingleOrDefaultAsync(c => c.IdComunidad == id, cancellationToken);
        if (comunidad is null) return null;

        comunidad.Nombre = solicitud.Nombre.Trim();
        comunidad.NombreAlternativo = NormalizarOpcional(solicitud.NombreAlternativo);
        comunidad.Descripcion = NormalizarOpcional(solicitud.Descripcion);
        comunidad.Observaciones = NormalizarOpcional(solicitud.Observaciones);
        comunidad.Ubicacion = CrearUbicacion(solicitud);
        comunidad.FechaActualizacion = DateTime.UtcNow;

        await db.SaveChangesAsync(cancellationToken);

        return CrearRespuesta(comunidad);
    }

    public async Task<bool> DesactivarAsync(int id, CancellationToken cancellationToken = default)
    {
        var comunidad = await db.Comunidades.SingleOrDefaultAsync(c => c.IdComunidad == id, cancellationToken);
        if (comunidad is null) return false;

        if (!comunidad.Activa) return true;

        comunidad.Activa = false;
        comunidad.FechaActualizacion = DateTime.UtcNow;
        await db.SaveChangesAsync(cancellationToken);
        return true;
    }


    private static void ValidarCoordenadas(CrearComunidadSolicitud solicitud)
    {
        if (solicitud.Longitud.HasValue != solicitud.Latitud.HasValue)
            throw new ValidationException("Debe proporcionar longitud y latitud juntas.");

        if (solicitud.Longitud is < -180 or > 180)
            throw new ValidationException("La longitud debe estar entre -180 y 180.");

        if (solicitud.Latitud is < -90 or > 90)
            throw new ValidationException("La latitud debe estar entre -90 y 90.");
    }

    private static Point? CrearUbicacion(CrearComunidadSolicitud solicitud)
    {
        if (solicitud.Longitud is null || solicitud.Latitud is null) return null;
        return FactoríaGeográfica.CreatePoint(new Coordinate(solicitud.Longitud.Value, solicitud.Latitud.Value));
    }

    private static ComunidadRespuesta CrearRespuesta(Comunidad comunidad)
    {
        return new ComunidadRespuesta(
            comunidad.IdComunidad,
            comunidad.Nombre,
            comunidad.NombreAlternativo,
            comunidad.Descripcion,
            comunidad.Observaciones,
            comunidad.Activa,
            comunidad.FechaCreacion,
            comunidad.FechaActualizacion,
            comunidad.Ubicacion?.X,
            comunidad.Ubicacion?.Y);
    }

    private static string? NormalizarOpcional(string? valor) => string.IsNullOrWhiteSpace(valor) ? null : valor.Trim();
}