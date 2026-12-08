using SikuaRutas.Api.Modulos.Segmentos.Contratos;

namespace SikuaRutas.Api.Modulos.Rutas.Contratos;

public sealed record SegmentoEnRutaRespuesta(int IdSegmento, int Orden, string Sentido, int ComunidadOrigen, string NombreComunidadOrigen, int ComunidadDestino, string NombreComunidadDestino, decimal DistanciaKm, string TipoCamino, string[] MediosTransporte, string? Dificultad, string? CondicionActual, string[] Caracteristicas, string? Observaciones, DateTime? FechaUltimaVerificacion, GeoJsonLineaSolicitud? Geometria);
