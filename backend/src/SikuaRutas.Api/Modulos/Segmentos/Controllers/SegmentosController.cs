using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using SikuaRutas.Api.Modulos.Segmentos.Contratos;
using SikuaRutas.Api.Modulos.Segmentos.Servicios;

namespace SikuaRutas.Api.Modulos.Segmentos.Controllers;

[ApiController]
[Route("api/segmentos")]
public sealed class SegmentosController(SegmentoServicio servicio) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<SegmentoRespuesta>>> Listar(CancellationToken cancellationToken) => Ok(await servicio.ListarAsync(cancellationToken));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<SegmentoRespuesta>> ObtenerPorId(int id, CancellationToken cancellationToken)
    {
        var segmento = await servicio.ObtenerPorIdAsync(id, cancellationToken);
        return segmento is null ? NotFound() : Ok(segmento);
    }

    [HttpPost]
    public async Task<ActionResult<SegmentoRespuesta>> Crear(CrearSegmentoSolicitud solicitud, CancellationToken cancellationToken)
    {
        try
        {
            var segmento = await servicio.CrearAsync(solicitud, cancellationToken);
            return CreatedAtAction(nameof(ObtenerPorId), new { id = segmento.IdSegmento }, segmento);
        }
        catch (ValidationException ex) { return ErrorValidacion(ex); }
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<SegmentoRespuesta>> Actualizar(int id, CrearSegmentoSolicitud solicitud, CancellationToken cancellationToken)
    {
        try
        {
            var segmento = await servicio.ActualizarAsync(id, solicitud, cancellationToken);
            return segmento is null ? NotFound() : Ok(segmento);
        }
        catch (ValidationException ex) { return ErrorValidacion(ex); }
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Desactivar(int id, CancellationToken cancellationToken)
    {
        try { return await servicio.DesactivarAsync(id, cancellationToken) ? NoContent() : NotFound(); }
        catch (ValidationException ex) { return ErrorValidacion(ex); }
    }

    private ObjectResult ErrorValidacion(ValidationException ex)
    {
        ModelState.AddModelError("Solicitud", ex.Message);
        return (ObjectResult)ValidationProblem(ModelState);
    }
}
