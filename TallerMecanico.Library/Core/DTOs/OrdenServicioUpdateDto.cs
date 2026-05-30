using System.ComponentModel.DataAnnotations;

namespace TallerMecanico.Library.Core.DTOs;

/// <summary>
/// DTO de entrada para actualizar una orden de servicio existente.
/// </summary>
public class OrdenServicioUpdateDto
{
    [Required]
    public DateTime FechaIngreso { get; set; }

    [MaxLength(500)]
    public string? DescripcionProblema { get; set; }

    public decimal? CostoEstimado { get; set; }

    [Required]
    [MaxLength(30)]
    public string Estado { get; set; } = null!;

    [Required]
    public int VehiculoId { get; set; }

    [Required]
    public int TipoServicioId { get; set; }
}
