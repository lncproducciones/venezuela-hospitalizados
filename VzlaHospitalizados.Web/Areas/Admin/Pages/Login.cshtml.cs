using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Claims;

namespace VzlaHospitalizados.Web.Areas.Admin.Pages;

public class LoginModel : PageModel
{
    [BindProperty] public string Email { get; set; } = string.Empty;
    [BindProperty] public string Password { get; set; } = string.Empty;
    public string ErrorMessage { get; set; } = string.Empty;

    public void OnGet() { }

    public async Task<IActionResult> OnPostAsync()
    {
        // Validación estricta solicitada para la prueba de contingencia
        if (Email == "TU_CORREO@DOMINIO.WEB" && Password == "TU_CONTRASEÑA_ADMIN")
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, Email),
                new Claim(ClaimTypes.Role, "Administrator")
            };

            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

            // Generar la cookie de identidad asíncronamente
            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(claimsIdentity));

            // Redireccionar al panel de procesamiento de archivos
            return RedirectToPage("/CargarCsv", new { area = "Admin" });
        }

        // Mitigación básica OWASP contra fuerza bruta en servidores comprometidos
        await Task.Delay(1000);
        ErrorMessage = "Usuario o clave incorrectos para el rol de Webmaster.";
        return Page();
    }
}