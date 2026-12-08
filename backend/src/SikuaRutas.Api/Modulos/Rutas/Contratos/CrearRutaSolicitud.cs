namespace SikuaRutas.Api.Modulos.Rutas.Contratos;

public sealed record CrearRutaSolicitud(int ComunidadOrigen, int ComunidadDestino, string? NombrePersonalizado, string? Descripcion, string? Observaciones, bool EsPrincipal, RutaSegmentoSolicitud[] Segmentos, bool? Activa = null);
