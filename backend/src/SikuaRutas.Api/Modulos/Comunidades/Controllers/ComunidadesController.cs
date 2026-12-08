using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using SikuaRutas.Api.Modulos.Comunidades.Contratos;
using SikuaRutas.Api.Modulos.Comunidades.Servicios;

namespace SikuaRutas.Api.Modulos.Comunidades.Controllers;

[ApiController]
[Route("api/comunidades")]
public sealed class ComunidadesController(ComunidadServicio servicio) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<ComunidadRespuesta>>> Listar(CancellationToken cancellationToken)
    {
        return Ok(await servicio.ListarAsync(cancellationToken));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ComunidadRespuesta>> ObtenerPorId(int id, CancellationToken cancellationToken)
    {
        var comunidad = await servicio.ObtenerPorIdAsync(id, cancellationToken);
        if (comunidad is null) return NotFound();
        return Ok(comunidad);
    }

    [HttpPost]
    public async Task<ActionResult<ComunidadRespuesta>> Crear(CrearComunidadSolicitud solicitud, CancellationToken cancellationToken)
    {
        try
        {
            var comunidad = await servicio.CrearAsync(solicitud, cancellationToken);
            return CreatedAtAction(nameof(ObtenerPorId), new { id = comunidad.IdComunidad }, comunidad);
        }
        catch (ValidationException ex)
        {
            ModelState.AddModelError(nameof(CrearComunidadSolicitud.Nombre), ex.Message);
            return ValidationProblem(ModelState);
        }
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<ComunidadRespuesta>> Actualizar(int id, CrearComunidadSolicitud solicitud, CancellationToken cancellationToken)
    {
        try
        {
            var comunidad = await servicio.ActualizarAsync(id, solicitud, cancellationToken);
            if (comunidad is null) return NotFound();
            return Ok(comunidad);
        }
        catch (ValidationException ex)
        {
            ModelState.AddModelError(nameof(CrearComunidadSolicitud.Nombre), ex.Message);
            return ValidationProblem(ModelState);
        }
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Desactivar(int id, CancellationToken cancellationToken)
    {
        var desactivada = await servicio.DesactivarAsync(id, cancellationToken);
        if (!desactivada) return NotFound();
        return NoContent();
    }
}