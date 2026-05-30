using Microsoft.EntityFrameworkCore;
using TallerMecanico.Library.Core.Entities;
using TallerMecanico.Library.Core.Interfaces;

namespace TallerMecanico.Library.Infrastructure.Repositories;

/// <summary>
/// Implementación del repositorio de OrdenServicio sobre EF Core.
/// Única clase que conoce el DbContext.
/// </summary>
public class OrdenServicioRepository : IOrdenServicioRepository
{
    private readonly TallerMecanicoDbContext _context;

    public OrdenServicioRepository(TallerMecanicoDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<OrdenServicio>> GetAllAsync()
    {
        return await _context.OrdenServicios
            .Include(o => o.Vehiculo)
            .Include(o => o.TipoServicio)
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<OrdenServicio?> GetByIdAsync(int id)
    {
        return await _context.OrdenServicios
            .Include(o => o.Vehiculo)
            .Include(o => o.TipoServicio)
            .FirstOrDefaultAsync(o => o.Id == id);
    }

    public async Task<OrdenServicio> AddAsync(OrdenServicio ordenServicio)
    {
        _context.OrdenServicios.Add(ordenServicio);
        await _context.SaveChangesAsync();
        return ordenServicio;
    }

    public async Task UpdateAsync(OrdenServicio ordenServicio)
    {
        _context.OrdenServicios.Update(ordenServicio);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(OrdenServicio ordenServicio)
    {
        _context.OrdenServicios.Remove(ordenServicio);
        await _context.SaveChangesAsync();
    }

    public async Task<bool> ExistsVehiculoAsync(int vehiculoId)
    {
        return await _context.Vehiculos.AnyAsync(v => v.Id == vehiculoId);
    }

    public async Task<bool> ExistsTipoServicioAsync(int tipoServicioId)
    {
        return await _context.TipoServicios.AnyAsync(t => t.Id == tipoServicioId);
    }
}
