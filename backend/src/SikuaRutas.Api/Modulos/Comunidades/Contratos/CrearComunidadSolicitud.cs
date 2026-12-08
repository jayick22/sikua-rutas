namespace SikuaRutas.Api.Modulos.Comunidades.Contratos;

public sealed record CrearComunidadSolicitud(string Nombre, string? NombreAlternativo = null, string? Descripcion = null, string? Observaciones = null, double? Longitud = null, double? Latitud = null);