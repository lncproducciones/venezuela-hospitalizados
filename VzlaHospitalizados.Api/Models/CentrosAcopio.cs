using System.ComponentModel;

namespace VzlaHospitalizados.Api.Models;

/// <summary>
/// Registro de centros de acopio de la comunidad civil.
/// </summary>
[Table("centrosacopio")]
[Index(nameof(Id), Name = "centrosacopio_pk", IsUnique = true)]
public class tblCentroAcopio
{
    /// <summary>
    /// Id único del registro.
    /// </summary>
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    [Column("id")]
    public int Id { get; set; }
    /// <summary>
    /// Tipo de centro de acopio (0: Personas, 1: Mascotas)
    /// </summary>
    [Column("modo")]
    [Required]
    [DefaultValue(0)]
    public int Modo { get; set; }
    /// <summary>
    /// Nombre del centro de acopio o representante
    /// </summary>
    [Column("nombrerazonsocial")]
    [MaxLength(100)]
    [Required]
    public string NombreRazonSocial { get; set; } = string.Empty;
    /// <summary>
    /// Ciudad donde está el centro de acopio.
    /// </summary>
    [Column("ciudad")]
    [MaxLength(100)]
    [Required]
    public string Ciudad { get; set; } = string.Empty;
    /// <summary>
    /// Estado donde está el centro de acopio.
    /// </summary>
    [Column("estado")]
    [MaxLength(50)]
    [Required]
    public string Estado { get; set; } = string.Empty;
    /// <summary>
    /// Número de contacto del centro de acopio.
    /// </summary>
    [Column("telefono")]
    [MaxLength(20)]
    [Required]
    public string Telefono { get; set; } = string.Empty;
    /// <summary>
    /// Opcional. Correo electrónico.
    /// </summary>
    [Column("correo")]
    [MaxLength(100)]
    [DefaultValue("")]
    public string Correo { get; set; } = string.Empty;
}
