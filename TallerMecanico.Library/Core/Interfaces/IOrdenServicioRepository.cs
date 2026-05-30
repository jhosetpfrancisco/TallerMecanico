using TallerMecanico.Library.Core.Entities;

namespace TallerMecanico.Library.Core.Interfaces;

/// <summary>
/// Contrato de acceso a datos para OrdenServicio (patrón Repository).
/// La implementación vive en Infrastructure.
/// </summary>
public interface IOrdenServicioRepository
{
    Task<IEnumerable<OrdenServicio>> GetAllAsync();
    Task<OrdenServicio?> GetByIdAsync(int id);
    Task<OrdenServicio> AddAsync(OrdenServicio ordenServicio);
    Task UpdateAsync(OrdenServicio ordenServicio);
    Task DeleteAsync(OrdenServicio ordenServicio);
    Task<bool> ExistsVehiculoAsync(int vehiculoId);
    Task<bool> ExistsTipoServicioAsync(int tipoServicioId);
}
