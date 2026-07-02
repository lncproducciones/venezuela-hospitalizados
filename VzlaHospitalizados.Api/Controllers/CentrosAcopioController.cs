namespace VzlaHospitalizados.Api;

[ApiController]
[Route("[controller]")]
public class CentrosAcopioController : ControllerBase
{
    private readonly ApiDbContext _context = new ();
    
    [HttpGet]
    [Route("list")]
    public async Task<Types.Services.ListCentrosAcopio> ListCentrosAcopio()
    {
        try
        {
            var rows = await _context.TblCentrosAcopio.AsNoTracking()
                .Select(x => new Types.CentroAcopio
                {
                    Id = x.Id,
                    NombreRazonSocial = x.NombreRazonSocial,
                    Estado = x.Estado,
                    Ciudad = x.Ciudad,
                    Telefono = x.Telefono,
                    Correo = x.Correo
                })
                .ToListAsync();
            var items = new Types.CentroAcopioCollection();
            items.AddRange(rows);

            return new Types.Services.ListCentrosAcopio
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
            return new Types.Services.ListCentrosAcopio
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
