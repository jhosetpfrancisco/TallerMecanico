using System.ComponentModel.DataAnnotations;

namespace TallerMecanico.Library.Core.DTOs;

/// <summary>
/// DTO de entrada para crear una orden de servicio.
/// No expone el Id (lo autogenera la BD) ni las entidades de navegación.
/// </summary>
public class OrdenServicioCreateDto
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
