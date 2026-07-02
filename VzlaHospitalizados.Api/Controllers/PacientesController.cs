namespace VzlaHospitalizados.Api;

[ApiController]
[Route("[controller]")]
public class PacientesController : ControllerBase
{
    private readonly ApiDbContext _context = new ();

    [HttpGet]
    [Route("list")]
    public async Task<Types.Services.ListPacientesResult> ListPacientes()
    {
        try
        {
            var rows = await _context.tblPacientesHospitalizados.AsNoTracking()
                .Select(x => new Types.PacienteHospitalizado
                {
                    Id = x.Id,
                    Cedula = x.Cedula,
                    Nombre = x.Nombre,
                    CentroAsistencial = x.CentroAsistencial,
                    Triage = x.Triage,
                    Status = x.Status
                })
                .ToListAsync();
            var items = new Types.PacienteHospitalizadoCollection();
            items.AddRange(rows);

            return new Types.Services.ListPacientesResult
            {
                Items = items,
                Operacion = new Types.Services.OperationResult
                {
                    Codigo = Types.Enums.OperationCodes.Ok,
                    Mensaje = "OK",
                    AffectedRows = items.Count
                }
            };
        }
        catch (Exception ex)
        {
            return new Types.Services.ListPacientesResult
            {
                Operacion = new Types.Services.OperationResult
                {
                    Codigo = Types.Enums.OperationCodes.ErrorInterno,
                    Mensaje = ex.Message,
                    Detalle = ex.ToString()
                }
            };
        }
    }
}
