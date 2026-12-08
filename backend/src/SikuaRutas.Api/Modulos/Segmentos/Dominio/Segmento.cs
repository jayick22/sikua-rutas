using NetTopologySuite.Geometries;

namespace SikuaRutas.Api.Modulos.Segmentos.Dominio;

public sealed class Segmento
{
    public int IdSegmento { get; set; }
    public int ComunidadAId { get; set; }
    public int ComunidadBId { get; set; }
    public decimal DistanciaKm { get; set; }
    public required string TipoCamino { get; set; }
    public string[] MediosTransporte { get; set; } = [];
    public string? Dificultad { get; set; }
    public string? CondicionActual { get; set; }
    public string[] Caracteristicas { get; set; } = [];
    public string? Observaciones { get; set; }
    public DateTime? FechaUltimaVerificacion { get; set; }
    public LineString? Geometria { get; set; }
    public bool Activo { get; set; } = true;
    public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
    public DateTime FechaActualizacion { get; set; } = DateTime.UtcNow;
}
