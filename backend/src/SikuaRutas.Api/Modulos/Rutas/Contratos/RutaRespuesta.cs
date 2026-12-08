namespace SikuaRutas.Api.Modulos.Rutas.Contratos;

public sealed record RutaRespuesta(int IdRuta, int ComunidadOrigen, string NombreComunidadOrigen, int ComunidadDestino, string NombreComunidadDestino, string? NombrePersonalizado, string? Descripcion, string? Observaciones, bool EsPrincipal, bool Activa, decimal DistanciaTotalKm, DateTime FechaCreacion, DateTime FechaActualizacion, IReadOnlyList<SegmentoEnRutaRespuesta> Segmentos);
