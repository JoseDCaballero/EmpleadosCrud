using System.ComponentModel.DataAnnotations;

namespace EmpleadosCrud.Models;

/// <summary>
/// Empleado registrado en la empresa (tabla dbo.Empleados).
/// Las validaciones se evalúan automáticamente en la API y devuelven HTTP 400 si algo no cumple.
/// </summary>
public class Empleado
{
    public int Id { get; set; }

    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [StringLength(120, ErrorMessage = "El nombre no puede exceder {1} caracteres.")]
    public string Nombre { get; set; } = string.Empty;

    [Required(ErrorMessage = "El teléfono es obligatorio.")]
    [StringLength(20, ErrorMessage = "El teléfono no puede exceder {1} caracteres.")]
    [RegularExpression(@"^\+?[0-9\s\-()]{7,20}$",
        ErrorMessage = "El teléfono solo puede contener dígitos, espacios, guiones, paréntesis y un '+' inicial (mínimo 7 caracteres).")]
    public string Telefono { get; set; } = string.Empty;

    [Required(ErrorMessage = "El puesto es obligatorio.")]
    [StringLength(80, ErrorMessage = "El puesto no puede exceder {1} caracteres.")]
    public string Puesto { get; set; } = string.Empty;

    [Required(ErrorMessage = "La fecha de ingreso es obligatoria.")]
    public DateOnly? FechaIngreso { get; set; }
}
