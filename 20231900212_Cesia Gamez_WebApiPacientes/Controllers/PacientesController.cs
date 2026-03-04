using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class PacientesController : ControllerBase
{
    private readonly PacienteAppService _appService;

    public PacientesController(PacienteAppService appService)
    {
        _appService = appService;
    }

    [HttpGet]
    public IActionResult ObtenerTodos() =>
        Ok(_appService.ObtenerTodos());

    [HttpGet("{id}")]
    public IActionResult ObtenerPorId(int id)
    {
        var paciente = _appService.ObtenerPorId(id);
        if (paciente == null) return NotFound("Paciente no encontrado.");
        return Ok(paciente);
    }

    [HttpPost]
    public IActionResult Agregar([FromBody] Paciente paciente)
    {
        try
        {
            var nuevo = _appService.Agregar(paciente);
            return CreatedAtAction(nameof(ObtenerPorId), new { id = nuevo.Id }, nuevo);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPut("{id}")]
    public IActionResult Modificar(int id, [FromBody] Paciente paciente)
    {
        try
        {
            var actualizado = _appService.Modificar(id, paciente);
            return Ok(actualizado);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpDelete("{id}")]
    public IActionResult Eliminar(int id)
    {
        var eliminado = _appService.Eliminar(id);
        if (!eliminado) return NotFound("Paciente no encontrado.");
        return NoContent();
    }
}