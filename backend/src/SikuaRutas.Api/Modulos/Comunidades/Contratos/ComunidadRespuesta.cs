namespace SikuaRutas.Api.Modulos.Comunidades.Contratos;

public sealed record ComunidadRespuesta(int IdComunidad, string Nombre, string? NombreAlternativo, string? Descripcion, string? Observaciones, bool Activa, DateTime FechaCreacion, DateTime FechaActualizacion, double? Longitud, double? Latitud);