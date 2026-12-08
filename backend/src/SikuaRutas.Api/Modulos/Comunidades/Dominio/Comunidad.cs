using NetTopologySuite.Geometries;

namespace SikuaRutas.Api.Modulos.Comunidades.Dominio;

public sealed class Comunidad
{
    public int IdComunidad { get; set; }
    public required string Nombre { get; set; }
    public string? NombreAlternativo { get; set; }
    public string? Descripcion { get; set; }
    public Point? Ubicacion { get; set; }
    public string? Observaciones { get; set; }
    public bool Activa { get; set; } = true;
    public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
    public DateTime FechaActualizacion { get; set; } = DateTime.UtcNow;
}