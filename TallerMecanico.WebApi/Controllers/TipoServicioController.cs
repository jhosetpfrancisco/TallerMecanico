using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TallerMecanico.Library.Core.Entities;
using TallerMecanico.Library.Infrastructure;

namespace TallerMecanico.WebApi.Controllers;

/// <summary>
/// Pregunta 4: Controlador autogenerado con inyección directa del DbContext.
/// No usa patrón Repository.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class TipoServicioController : ControllerBase
{
    private readonly TallerMecanicoDbContext _context;

    public TipoServicioController(TallerMecanicoDbContext context)
    {
        _context = context;
    }

    // GET: api/tiposervicio
    [HttpGet]
    public async Task<ActionResult<IEnumerable<TipoServicio>>> GetTipoServicios()
    {
        return await _context.TipoServicios.ToListAsync();
    }

    // GET: api/tiposervicio/5
    [HttpGet("{id}")]
    public async Task<ActionResult<TipoServicio>> GetTipoServicio(int id)
    {
        var tipoServicio = await _context.TipoServicios.FindAsync(id);

        if (tipoServicio is null)
        {
            return NotFound();
        }

        return tipoServicio;
    }

    // POST: api/tiposervicio
    [HttpPost]
    public async Task<ActionResult<TipoServicio>> PostTipoServicio(TipoServicio tipoServicio)
    {
        _context.TipoServicios.Add(tipoServicio);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetTipoServicio), new { id = tipoServicio.Id }, tipoServicio);
    }

    // PUT: api/tiposervicio/5
    [HttpPut("{id}")]
    public async Task<IActionResult> PutTipoServicio(int id, TipoServicio tipoServicio)
    {
        if (id != tipoServicio.Id)
        {
            return BadRequest("El Id de la ruta no coincide con el Id del cuerpo.");
        }

        var existente = await _context.TipoServicios.FindAsync(id);
        if (existente is null)
        {
            return NotFound();
        }

        existente.Nombre = tipoServicio.Nombre;
        existente.PrecioBase = tipoServicio.PrecioBase;

        await _context.SaveChangesAsync();

        return NoContent();
    }

    // DELETE: api/tiposervicio/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteTipoServicio(int id)
    {
        var tipoServicio = await _context.TipoServicios.FindAsync(id);
        if (tipoServicio is null)
        {
            return NotFound();
        }

        _context.TipoServicios.Remove(tipoServicio);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
