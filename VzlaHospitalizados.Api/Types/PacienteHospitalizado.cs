namespace VzlaHospitalizados.Api.Types;

public class PacienteHospitalizado
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Cedula { get; set; } = string.Empty;
    public string CentroAsistencial { get; set; } = string.Empty;
    public string Triage { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public DateTimeOffset FechaRegistro { get; set; } = DateTimeOffset.UtcNow;
}

public class PacienteHospitalizadoCollection : List<PacienteHospitalizado> { }