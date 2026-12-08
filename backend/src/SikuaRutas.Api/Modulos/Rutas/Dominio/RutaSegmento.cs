using SikuaRutas.Api.Modulos.Segmentos.Dominio;

namespace SikuaRutas.Api.Modulos.Rutas.Dominio;

public sealed class RutaSegmento
{
    public int IdRuta { get; set; }
    public int Orden { get; set; }
    public int IdSegmento { get; set; }
    public required string Sentido { get; set; }
    public Ruta Ruta { get; set; } = null!;
    public Segmento Segmento { get; set; } = null!;
}
