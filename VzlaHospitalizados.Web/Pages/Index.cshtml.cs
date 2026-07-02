using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using VzlaHospitalizados.Core.Data;
using VzlaHospitalizados.Core.Models;

namespace VzlaHospitalizados.Web.Pages;

public class IndexModel : PageModel
{
    private readonly HospitalDbContext _context;

    public IndexModel(HospitalDbContext context)
    {
        _context = context;
    }

    public List<PacienteHospitalizado> Pacientes { get; set; } = new();

    // Listas dinámicas para poblar los elementos <select> (Dropdowns) en la vista
    public List<string> CentrosAsistenciales { get; set; } = new();
    public List<string> EstatusDisponibles { get; set; } = new();

    // Propiedades vinculadas para la búsqueda simultánea de datos
    [BindProperty(SupportsGet = true)]
    public string? FiltroCedula { get; set; }

    [BindProperty(SupportsGet = true)]
    public string? FiltroNombre { get; set; }

    [BindProperty(SupportsGet = true)]
    public string? FiltroCentro { get; set; }

    [BindProperty(SupportsGet = true)]
    public string? FiltroStatus { get; set; }

    // Propiedades requeridas para la paginación segmentada (De 20 en 20)
    [BindProperty(SupportsGet = true)]
    public int PaginaActual { get; set; } = 1;
    public int TotalPaginas { get; set; }
    public int TotalRegistrosEncontrados { get; set; }
    public int TotalRegistrosSistema { get; set; } // Conteo total absoluto en la base de datos

    public async Task OnGetAsync()
    {
        // Asegurar que la página no sea menor que 1
        if (PaginaActual < 1) PaginaActual = 1;

        // 1. OBTENER EL TOTAL DE REGISTROS ABSOLUTO EN EL SISTEMA
        TotalRegistrosSistema = await _context.Pacientes.CountAsync();

        // 2. CARGA DE LISTAS ÚNICAS PARA LOS DROPDOWNS (Agrupados y ordenados)
        CentrosAsistenciales = await _context.Pacientes
            .AsNoTracking()
            .Where(p => p.CentroAsistencial != null && p.CentroAsistencial != "")
            .Select(p => p.CentroAsistencial)
            .Distinct()
            .OrderBy(c => c)
            .ToListAsync();

        EstatusDisponibles = await _context.Pacientes
            .AsNoTracking()
            .Where(p => p.Status != null && p.Status != "")
            .Select(p => p.Status)
            .Distinct()
            .OrderBy(e => e)
            .ToListAsync();

        // 3. CONSTRUCCIÓN DE LA CONSULTA PRINCIPAL CON FILTROS
        var query = _context.Pacientes.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(FiltroCedula))
        {
            query = query.Where(p => p.Cedula.Contains(FiltroCedula.Trim()));
        }

        if (!string.IsNullOrWhiteSpace(FiltroNombre))
        {
            query = query.Where(p => EF.Functions.ILike(p.Nombre, $"%{FiltroNombre.Trim()}%"));
        }

        if (!string.IsNullOrWhiteSpace(FiltroCentro))
        {
            query = query.Where(p => p.CentroAsistencial == FiltroCentro);
        }

        if (!string.IsNullOrWhiteSpace(FiltroStatus))
        {
            query = query.Where(p => p.Status == FiltroStatus);
        }

        // 4. LÓGICA DE PAGINACIÓN SIN LÍMITES SINTÉTICOS
        // Obtenemos el total de registros que coinciden con la búsqueda actual
        TotalRegistrosEncontrados = await query.CountAsync();

        // Tamaño de página: 20 registros por página
        int registrosPorPagina = 20;
        TotalPaginas = (int)Math.Ceiling((double)TotalRegistrosEncontrados / registrosPorPagina);

        // Ajustar consistencia de páginas
        if (TotalPaginas < 1) TotalPaginas = 1;
        if (PaginaActual > TotalPaginas) PaginaActual = TotalPaginas;

        // Ejecutar consulta segmentada eficiente mediante Skip y Take
        Pacientes = await query
            .OrderByDescending(p => p.FechaRegistro)
            .Skip((PaginaActual - 1) * registrosPorPagina)
            .Take(registrosPorPagina)
            .ToListAsync();
    }
}