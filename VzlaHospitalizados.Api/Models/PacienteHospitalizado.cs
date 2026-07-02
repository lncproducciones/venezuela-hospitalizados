namespace VzlaHospitalizados.Api.Models;

/// <summary>
/// Registro de pacientes hospitalzados.
/// </summary>
[Table("PacientesHospitalizados")]
[Index(nameof(Cedula), Name = "IX_PacientesHospitalizados_Cedula", IsUnique = true)]
public class tblPacienteHospitalizado
{
    /// <summary>
    /// Id único del registro.
    /// </summary>
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    [Column("Id")]
    public int Id { get; set; }
    [Column("Nombre")]
    [MaxLength(150)]
    public string Nombre { get; set; } = string.Empty;
    [Column("Cedula")]
    [MaxLength(20)]
    public string Cedula { get; set; } = string.Empty;
    [Column("CentroAsistencial")]
    [MaxLength(200)]
    public string CentroAsistencial { get; set; } = string.Empty;
    [Column("Triage")]
    [MaxLength(50)]
    public string Triage { get; set; } = string.Empty;
    [Column("Status")]
    [MaxLength(50)]
    public string Status { get; set; } = string.Empty;
    [Column("FechaRegistro", TypeName = "timestamp with time zone")]
    public DateTimeOffset FechaRegistro { get; set; } = DateTimeOffset.UtcNow;
}