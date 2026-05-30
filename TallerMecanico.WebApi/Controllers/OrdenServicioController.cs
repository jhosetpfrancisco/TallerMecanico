using Microsoft.AspNetCore.Mvc;
using TallerMecanico.Library.Core.DTOs;
using TallerMecanico.Library.Core.Interfaces;

namespace TallerMecanico.WebApi.Controllers;

/// <summary>
/// Pregunta 5: Controlador de OrdenServicio con patrón Repository.
/// Depende de la interfaz IOrdenServicioService (inyección de dependencias),
/// no conoce el DbContext ni el repositorio concreto.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class OrdenServicioController : ControllerBase
{
    private readonly IOrdenServicioService _service;

    public OrdenServicioController(IOrdenServicioService service)
    {
        _service = service;
    }

    // GET: api/ordenservicio
    [HttpGet]
    public async Task<ActionResult<IEnumerable<OrdenServicioDto>>> GetAll()
    {
        var ordenes = await _service.GetAllAsync();
        return Ok(ordenes);
    }

    // GET: api/ordenservicio/5
    [HttpGet("{id}")]
    public async Task<ActionResult<OrdenServicioDto>> GetById(int id)
    {
        var orden = await _service.GetByIdAsync(id);
        if (orden is null)
        {
            return NotFound();
        }

        return Ok(orden);
    }

    // POST: api/ordenservicio
    [HttpPost]
    public async Task<ActionResult<OrdenServicioDto>> Create(OrdenServicioCreateDto dto)
    {
        var creada = await _service.CreateAsync(dto);
        if (creada is null)
        {
            return BadRequest("El VehiculoId o el TipoServicioId no existen.");
        }

        return CreatedAtAction(nameof(GetById), new { id = creada.Id }, creada);
    }

    // PUT: api/ordenservicio/5
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, OrdenServicioUpdateDto dto)
    {
        var actualizado = await _service.UpdateAsync(id, dto);
        if (!actualizado)
        {
            return NotFound("La orden no existe o el VehiculoId/TipoServicioId no son válidos.");
        }

        return NoContent();
    }

    // DELETE: api/ordenservicio/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var eliminado = await _service.DeleteAsync(id);
        if (!eliminado)
        {
            return NotFound();
        }

        return NoContent();
    }
}
