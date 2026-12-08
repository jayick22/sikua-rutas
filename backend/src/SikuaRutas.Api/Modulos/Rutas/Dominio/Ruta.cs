namespace SikuaRutas.Api.Modulos.Rutas.Dominio;

public sealed class Ruta
{
    public int IdRuta { get; set; }
    public int ComunidadOrigenId { get; set; }
    public int ComunidadDestinoId { get; set; }
    public string? NombrePersonalizado { get; set; }
    public string? Descripcion { get; set; }
    public string? Observaciones { get; set; }
    public bool EsPrincipal { get; set; }
    public bool Activa { get; set; } = true;
    public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
    public DateTime FechaActualizacion { get; set; } = DateTime.UtcNow;
    public ICollection<RutaSegmento> Segmentos { get; set; } = new List<RutaSegmento>();
}
