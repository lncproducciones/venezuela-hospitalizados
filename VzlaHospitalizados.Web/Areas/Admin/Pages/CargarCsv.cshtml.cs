using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using VzlaHospitalizados.Core.Data;
using VzlaHospitalizados.Core.Models;

namespace VzlaHospitalizados.Web.Pages.Admin;

public class CargarCsvModel : PageModel
{
    private readonly HospitalDbContext _context;
    private readonly IWebHostEnvironment _environment;

    public CargarCsvModel(HospitalDbContext context, IWebHostEnvironment environment)
    {
        _context = context;
        _environment = environment;
    }

    [BindProperty]
    public IFormFile? ArchivoCsv { get; set; }

    // Propiedades expuestas de manera exacta para la renderización en la vista HTML
    public string Message { get; set; } = string.Empty;
    public string ErrorMessage { get; set; } = string.Empty;

    public void OnGet() { }

    public async Task<IActionResult> OnPostAsync()
    {
        if (ArchivoCsv == null || ArchivoCsv.Length == 0)
        {
            ErrorMessage = "Por favor, seleccione un archivo CSV válido.";
            return Page();
        }

        var extension = Path.GetExtension(ArchivoCsv.FileName).ToLowerInvariant();
        if (extension != ".csv")
        {
            ErrorMessage = "Solo se permiten archivos con extensión .csv";
            return Page();
        }

        string uplFolder = Path.Combine(_environment.ContentRootPath, "upl");
        if (!Directory.Exists(uplFolder))
        {
            Directory.CreateDirectory(uplFolder);
        }

        string fileName = $"{Guid.NewGuid()}_{Path.GetFileName(ArchivoCsv.FileName)}";
        string filePath = Path.Combine(uplFolder, fileName);

        try
        {
            await using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await ArchivoCsv.CopyToAsync(stream);
            }

            int procesados = 0;
            int saltados = 0;
            int temporalesGeneradas = 0;

            // Filtro de control en memoria para duplicados internos del lote CSV
            var cedulasEnArchivo = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            using (var reader = new StreamReader(filePath, System.Text.Encoding.UTF8))
            {
                string? linea;
                bool isFirstLine = true;

                while ((linea = await reader.ReadLineAsync()) != null)
                    {
                    if (string.IsNullOrWhiteSpace(linea)) continue;

                    var datos = linea.Split(',');
                    if (datos.Length < 6) continue;

                    string nombre = datos[0].Trim().Replace("\"", "");
                    string centro = datos[1].Trim().Replace("\"", "");
                    string cedula = datos[3].Trim().Replace("\"", "");
                    string status = datos[5].Trim().Replace("\"", "");

                    if (isFirstLine && (nombre.StartsWith("Nombre") || cedula.Contains("Cédula")))
                    {
                        isFirstLine = false;
                        continue;
                    }
                    isFirstLine = false;

                    // CONTROL MATEMÁTICO ESTRICTO CONTRA VARCHAR(20) DE POSTGRESQL
                    if (string.IsNullOrWhiteSpace(cedula) || 
                        cedula.Equals("sin información", StringComparison.OrdinalIgnoreCase) || 
                        cedula.Equals("sin info", StringComparison.OrdinalIgnoreCase))
                    {
                        temporalesGeneradas++;
                        
                        // Prefijo fijo de control ("T-") -> 2 caracteres
                        // Hash aleatorio ultracorto único -> 4 caracteres (Ej: a1b2)
                        // Conector estático ("-") -> 1 caracter
                        // Total consumido fijo = 7 caracteres. Nos restan un máximo de 13 para el nombre.
                        string hashCorto = Guid.NewGuid().ToString().Substring(0, 4);
                        string nombreLimpio = nombre.Replace(" ", "");
                        
                        if (nombreLimpio.Length > 13)
                        {
                            nombreLimpio = nombreLimpio.Substring(0, 13);
                        }

                        // Formato resultante exacto: T-[Nombre13chars]-[Hash4chars] => Máximo 20 caracteres exactos.
                        cedula = $"T-{nombreLimpio}-{hashCorto}"; 
                    }

                    // Salvaguarda final: si una cédula real de entrada del archivo viene corrupta o deformada y supera los 20 dígitos
                    if (cedula.Length > 20)
                    {
                        cedula = cedula.Substring(0, 20);
                    }

                    // Duplicados dentro del archivo
                    if (cedulasEnArchivo.Contains(cedula))
                    {
                        saltados++;
                        continue;
                    }
                    cedulasEnArchivo.Add(cedula);

                    // Duplicados contra la base de datos real en producción
                    var existeEnDb = await _context.Pacientes.AnyAsync(p => p.Cedula == cedula);
                    if (existeEnDb)
                    {
                        saltados++;
                        continue; 
                    }

                    // Mapeo e inyección limpia
                    var nuevoPaciente = new PacienteHospitalizado
                    {
                        Nombre = nombre,
                        Cedula = cedula,
                        CentroAsistencial = centro,
                        Triage = "N/A",
                        Status = string.IsNullOrWhiteSpace(status) ? "Estable" : status,
                        FechaRegistro = DateTime.UtcNow
                    };
                    
                    await _context.Pacientes.AddAsync(nuevoPaciente);
                    procesados++;
                }
            }

            // Guardado atómico total libre de excepciones relacionales
            await _context.SaveChangesAsync();

            Message = $"Procesamiento de contingencia completado con éxito. Nuevos registros incluidos: {procesados} (Se crearon {temporalesGeneradas} claves identificadoras restringidas por el límite de 20 caracteres). Duplicados omitidos de manera segura: {saltados}.";
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Error crítico de procesamiento: {ex.Message}";
        }
        finally
        {
            if (System.IO.File.Exists(filePath))
            {
                System.IO.File.Delete(filePath);
            }
        }

        return Page();
    }
}