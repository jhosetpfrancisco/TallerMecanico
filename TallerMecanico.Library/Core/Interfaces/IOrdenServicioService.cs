using TallerMecanico.Library.Core.DTOs;

namespace TallerMecanico.Library.Core.Interfaces;

/// <summary>
/// Contrato de la capa de servicio (lógica de negocio + mapeo a DTOs).
/// El controlador depende de esta interfaz, no del repositorio ni del DbContext.
/// </summary>
public interface IOrdenServicioService
{
    Task<IEnumerable<OrdenServicioDto>> GetAllAsync();
    Task<OrdenServicioDto?> GetByIdAsync(int id);

    /// <summary>Crea una orden. Devuelve null si el Vehiculo o TipoServicio no existen.</summary>
    Task<OrdenServicioDto?> CreateAsync(OrdenServicioCreateDto dto);

    /// <summary>Actualiza una orden. Devuelve false si no existe la orden o las FKs son inválidas.</summary>
    Task<bool> UpdateAsync(int id, OrdenServicioUpdateDto dto);

    /// <summary>Elimina una orden. Devuelve false si no existe.</summary>
    Task<bool> DeleteAsync(int id);
}
