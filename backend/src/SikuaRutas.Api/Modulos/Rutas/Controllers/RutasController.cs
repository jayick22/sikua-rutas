using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using SikuaRutas.Api.Modulos.Rutas.Contratos;
using SikuaRutas.Api.Modulos.Rutas.Servicios;

namespace SikuaRutas.Api.Modulos.Rutas.Controllers;

[ApiController]
[Route("api/rutas")]
public sealed class RutasController(RutaServicio servicio) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<RutaRespuesta>>> Listar(CancellationToken cancellationToken) => Ok(await servicio.ListarAsync(cancellationToken));

    [HttpGet("buscar")]
    public async Task<ActionResult<IReadOnlyList<RutaRespuesta>>> Buscar([FromQuery] int origen, [FromQuery] int destino, CancellationToken cancellationToken)
    {
        if (origen <= 0 || destino <= 0 || origen == destino)
        {
            ModelState.AddModelError("origen/destino", "Indique dos comunidades distintas con ids válidos.");
            return ValidationProblem(ModelState);
        }
        return Ok(await servicio.BuscarAsync(origen, destino, cancellationToken));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<RutaRespuesta>> ObtenerPorId(int id, CancellationToken cancellationToken)
    {
        var ruta = await servicio.ObtenerPorIdAsync(id, cancellationToken);
        return ruta is null ? NotFound() : Ok(ruta);
    }

    [HttpPost]
    public async Task<ActionResult<RutaRespuesta>> Crear(CrearRutaSolicitud solicitud, CancellationToken cancellationToken)
    {
        try
        {
            var ruta = await servicio.CrearAsync(solicitud, cancellationToken);
            return CreatedAtAction(nameof(ObtenerPorId), new { id = ruta.IdRuta }, ruta);
        }
        catch (ValidationException ex) { return ErrorValidacion(ex); }
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<RutaRespuesta>> Actualizar(int id, CrearRutaSolicitud solicitud, CancellationToken cancellationToken)
    {
        try
        {
            var ruta = await servicio.ActualizarAsync(id, solicitud, cancellationToken);
            return ruta is null ? NotFound() : Ok(ruta);
        }
        catch (ValidationException ex) { return ErrorValidacion(ex); }
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Desactivar(int id, CancellationToken cancellationToken) => await servicio.DesactivarAsync(id, cancellationToken) ? NoContent() : NotFound();

    private ObjectResult ErrorValidacion(ValidationException ex)
    {
        ModelState.AddModelError("Solicitud", ex.Message);
        return (ObjectResult)ValidationProblem(ModelState);
    }
}
