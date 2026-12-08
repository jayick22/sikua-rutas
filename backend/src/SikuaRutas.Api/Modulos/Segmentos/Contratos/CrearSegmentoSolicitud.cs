namespace SikuaRutas.Api.Modulos.Segmentos.Contratos;

public sealed record CrearSegmentoSolicitud(int ComunidadA, int ComunidadB, decimal DistanciaKm, string TipoCamino, string[] MediosTransporte, string? Dificultad = null, string? CondicionActual = null, string[]? Caracteristicas = null, string? Observaciones = null, DateTime? FechaUltimaVerificacion = null, GeoJsonLineaSolicitud? Geometria = null);
