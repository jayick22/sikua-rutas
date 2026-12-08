namespace SikuaRutas.Api.Modulos.Segmentos.Contratos;

public sealed record SegmentoRespuesta(int IdSegmento, int ComunidadA, int ComunidadB, decimal DistanciaKm, string TipoCamino, string[] MediosTransporte, string? Dificultad, string? CondicionActual, string[] Caracteristicas, string? Observaciones, DateTime? FechaUltimaVerificacion, GeoJsonLineaSolicitud? Geometria, bool Activo, DateTime FechaCreacion, DateTime FechaActualizacion);
