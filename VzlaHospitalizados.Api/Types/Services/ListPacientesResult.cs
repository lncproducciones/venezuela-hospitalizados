namespace VzlaHospitalizados.Api.Types.Services;

public class ListPacientesResult : ServiceResult
{
    public PacienteHospitalizadoCollection Items { get; set; } = new ();
}
