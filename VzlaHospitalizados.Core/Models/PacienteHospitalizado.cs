using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VzlaHospitalizados.Core.Models;

[Table("PacientesHospitalizados")]
public class PacienteHospitalizado
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }

    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [StringLength(150, ErrorMessage = "El nombre no puede exceder los 150 caracteres.")]
    public string Nombre { get; set; } = string.Empty;

    [Required(ErrorMessage = "La cédula es obligatoria.")]
    [StringLength(20, ErrorMessage = "La cédula no puede exceder los 20 caracteres.")]
    // El índice único se configurará mediante Fluent API en el DbContext
    public string Cedula { get; set; } = string.Empty;

    [Required(ErrorMessage = "El centro asistencial es obligatorio.")]
    [StringLength(200, ErrorMessage = "El centro asistencial no puede exceder los 200 caracteres.")]
    public string CentroAsistencial { get; set; } = string.Empty;

    [Required(ErrorMessage = "El Triage es obligatorio.")]
    [StringLength(50, ErrorMessage = "El triage no puede exceder los 50 caracteres.")]
    public string Triage { get; set; } = string.Empty; // Verde, Amarillo, Rojo

    [Required(ErrorMessage = "El estatus es obligatorio.")]
    [StringLength(50, ErrorMessage = "El estatus no puede exceder los 50 caracteres.")]
    public string Status { get; set; } = string.Empty; // Estable, Crítico, Dado de alta

    [Required]
    public DateTime FechaRegistro { get; set; } = DateTime.UtcNow;
}