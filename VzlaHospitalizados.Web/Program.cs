using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
// Se incluye el espacio de nombres exacto donde reside tu DbContext en la capa Core
using VzlaHospitalizados.Core.Data; 

var builder = WebApplication.CreateBuilder(args);

// 1. Configurar la cadena de conexión optimizada hacia PostgreSQL
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") 
    ?? "Host=localhost;Database=vzlahospitalizados_db;Username=postgres;Password=tu_clave_segura";

// REGISTRO CRÍTICO: Inyección de HospitalDbContext exigido por tus PageModels
builder.Services.AddDbContext<HospitalDbContext>(options =>
    options.UseNpgsql(connectionString));

// 2. Configurar el esquema de autenticación por Cookies nativa para el Administrador
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Admin/Login"; 
        options.AccessDeniedPath = "/Error";
        options.ExpireTimeSpan = TimeSpan.FromHours(2); // Tiempo límite de sesión segura por inactividad
    });

// 3. Restringir el acceso a la carpeta de administración obligatoriamente
builder.Services.AddRazorPages(options =>
{
    options.Conventions.AuthorizeAreaFolder("Admin", "/");
    options.Conventions.AllowAnonymousToAreaPage("Admin", "/Login");
});

var app = builder.Build();

// 4. Configuración del Pipeline de Middleware (Producción vs Desarrollo)
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

// 5. SECUENCIA ESTRICTA DE ENRUTAMIENTO Y SEGURIDAD
app.UseRouting();          // Determina el endpoint solicitado

app.UseAuthentication();   // Valida quién es el usuario (Webmaster)
app.UseAuthorization();    // Verifica los permisos de acceso sobre la ruta

// 6. Ejecución de Endpoints
app.MapRazorPages();       // Procesa la página Razor correspondiente

// Ejecución asíncrona nativa por defecto de .NET 10
await app.RunAsync();