using TallerMecanico.Library.Core.DTOs;
using TallerMecanico.Library.Core.Entities;
using TallerMecanico.Library.Core.Interfaces;

namespace TallerMecanico.Library.Infrastructure.Services;

/// <summary>
/// Capa de negocio para OrdenServicio: valida reglas (FKs existentes),
/// orquesta el repositorio y mapea entre entidades y DTOs.
/// </summary>
public class OrdenServicioService : IOrdenServicioService
{
    private readonly IOrdenServicioRepository _repository;

    public OrdenServicioService(IOrdenServicioRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<OrdenServicioDto>> GetAllAsync()
    {
        var ordenes = await _repository.GetAllAsync();
        return ordenes.Select(MapToDto);
    }

    public async Task<OrdenServicioDto?> GetByIdAsync(int id)
    {
        var orden = await _repository.GetByIdAsync(id);
        return orden is null ? null : MapToDto(orden);
    }

    public async Task<OrdenServicioDto?> CreateAsync(OrdenServicioCreateDto dto)
    {
        // Regla de negocio: las FKs deben existir antes de crear la orden.
        if (!await _repository.ExistsVehiculoAsync(dto.VehiculoId) ||
            !await _repository.ExistsTipoServicioAsync(dto.TipoServicioId))
        {
            return null;
        }

        var orden = new OrdenServicio
        {
            FechaIngreso = dto.FechaIngreso,
            DescripcionProblema = dto.DescripcionProblema,
            CostoEstimado = dto.CostoEstimado,
            Estado = dto.Estado,
            VehiculoId = dto.VehiculoId,
            TipoServicioId = dto.TipoServicioId
        };

        var creada = await _repository.AddAsync(orden);

        // Recargar con navegaciones para devolver el DTO completo.
        var completa = await _repository.GetByIdAsync(creada.Id);
        return MapToDto(completa!);
    }

    public async Task<bool> UpdateAsync(int id, OrdenServicioUpdateDto dto)
    {
        var orden = await _repository.GetByIdAsync(id);
        if (orden is null)
        {
            return false;
        }

        if (!await _repository.ExistsVehiculoAsync(dto.VehiculoId) ||
            !await _repository.ExistsTipoServicioAsync(dto.TipoServicioId))
        {
            return false;
        }

        orden.FechaIngreso = dto.FechaIngreso;
        orden.DescripcionProblema = dto.DescripcionProblema;
        orden.CostoEstimado = dto.CostoEstimado;
        orden.Estado = dto.Estado;
        orden.VehiculoId = dto.VehiculoId;
        orden.TipoServicioId = dto.TipoServicioId;

        await _repository.UpdateAsync(orden);
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var orden = await _repository.GetByIdAsync(id);
        if (orden is null)
        {
            return false;
        }

        await _repository.DeleteAsync(orden);
        return true;
    }

    // Mapeo entidad -> DTO de lectura.
    private static OrdenServicioDto MapToDto(OrdenServicio o) => new()
    {
        Id = o.Id,
        FechaIngreso = o.FechaIngreso,
        DescripcionProblema = o.DescripcionProblema,
        CostoEstimado = o.CostoEstimado,
        Estado = o.Estado,
        VehiculoId = o.VehiculoId,
        VehiculoPlaca = o.Vehiculo?.Placa,
        TipoServicioId = o.TipoServicioId,
        TipoServicioNombre = o.TipoServicio?.Nombre
    };
}
