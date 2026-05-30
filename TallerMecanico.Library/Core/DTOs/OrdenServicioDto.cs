namespace TallerMecanico.Library.Core.DTOs;

/// <summary>
/// DTO de lectura: lo que la API devuelve al cliente.
/// Incluye datos descriptivos del vehículo y tipo de servicio (no solo los Ids).
/// </summary>
public class OrdenServicioDto
{
    public int Id { get; set; }
    public DateTime FechaIngreso { get; set; }
    public string? DescripcionProblema { get; set; }
    public decimal? CostoEstimado { get; set; }
    public string Estado { get; set; } = null!;

    public int VehiculoId { get; set; }
    public string? VehiculoPlaca { get; set; }

    public int TipoServicioId { get; set; }
    public string? TipoServicioNombre { get; set; }
}
