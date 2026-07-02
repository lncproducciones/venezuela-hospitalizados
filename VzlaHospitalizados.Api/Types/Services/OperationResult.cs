namespace VzlaHospitalizados.Api.Types.Services;

public class OperationResult
{
    public Enums.OperationCodes Codigo { get; set; } = Enums.OperationCodes.NoEjecuto;
    public string Mensaje { get; set; } = string.Empty;
    public string Detalle { get; set; } = string.Empty;
    public int AffectedRows { get; set; } = 0;
}
