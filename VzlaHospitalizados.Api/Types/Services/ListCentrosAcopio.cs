namespace VzlaHospitalizados.Api.Types.Services;

public class ListCentrosAcopio : ServiceResult
{
    public CentroAcopioCollection Items { get; set; } = new ();
}
