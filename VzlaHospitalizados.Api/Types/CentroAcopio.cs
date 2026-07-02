namespace VzlaHospitalizados.Api.Types;

public class CentroAcopio
{
    /// <summary>
    /// Id único del registro.
    /// </summary>
    public int Id { get; set; }
    /// <summary>
    /// Tipo de centro de acopio (0: Personas, 1: Mascotas)
    /// </summary>
    [Required]
    public int Modo { get; set; } = 0;
    /// <summary>
    /// Nombre del centro de acopio o representante
    /// </summary>
    [MaxLength(100)]
    [Required]
    public string NombreRazonSocial { get; set; } = string.Empty;
    /// <summary>
    /// Ciudad donde está el centro de acopio.
    /// </summary>
    [MaxLength(100)]
    [Required]
    public string Ciudad { get; set; } = string.Empty;
    /// <summary>
    /// Estado donde está el centro de acopio.
    /// </summary>
    [MaxLength(50)]
    [Required]
    public string Estado { get; set; } = string.Empty;
    /// <summary>
    /// Número de contacto del centro de acopio.
    /// </summary>
    [MaxLength(20)]
    [Required]
    public string Telefono { get; set; } = string.Empty;
    /// <summary>
    /// Opcional. Correo electrónico.
    /// </summary>
    [MaxLength(100)]
    public string Correo { get; set; } = string.Empty;
}

public class CentroAcopioCollection : List<CentroAcopio> { }
