# Vzla Hospitalizados

Una plataforma ciudadana, sin fines de lucro, para ayudar a localizar personas hospitalizadas tras los dos terremotos en Venezuela. La web consolida reportes hospitalarios y reportes públicos (redes sociales) de forma manual y los pone a disposición como un motor de búsqueda para familiares y allegados.

La intención y la historia del proyecto están descritas en: `VzlaHospitalizados.Web/Pages/acercade.cshtml`.

## Características principales
- Motor de búsqueda de personas hospitalizadas por centro médico.
- Datos consolidados manualmente a partir de reportes hospitalarios y aportes en redes sociales.
- Área de administración protegida por autenticación por cookies (ruta de login: `/Admin/Login`).
- Proyecto gratuito, sin publicidad ni monetización.

## Stack
- Lenguajes: C# (ASP.NET Razor Pages), HTML, CSS
- Framework / Runtime: .NET 10 (net10.0) — Razor Pages
- Persistencia: Entity Framework Core + Npgsql (PostgreSQL)
- Notable:
  - Microsoft.EntityFrameworkCore.Design
  - Npgsql.EntityFrameworkCore.PostgreSQL

## Estructura relevante (resumen)
```
VzlaHospitalizados.Web/        Aplicación web (Razor Pages, wwwroot, Pages/, Program.cs)
VzlaHospitalizados.Core/       Lógica y acceso a datos (DbContext, modelos)
VzlaHospitalizados.slnx       Solución .NET
VzlaHospitalizados.Web/Pages/  Páginas Razor (Index, Privacy, acercade, Error, Shared)
VzlaHospitalizados.Web/wwwroot Contenido estático (imágenes, css, js)
VzlaHospitalizados.Web/publish.sh  Script de publicación
Migrations/                   Migraciones EF (dentro de Web o Core según versión)
LICENSE
HUMANS.md
```

## Requisitos
- .NET 10 SDK instalado (dotnet 10)
- PostgreSQL (o una cadena de conexión compatible con Npgsql)
- (Opcional) dotnet-ef si quieres aplicar migraciones manualmente desde la CLI

## Configuración rápida (desarrollo)
1. Clona el repositorio:
   ```bash
   git clone https://github.com/lncproducciones/venezuela-hospitalizados.git
   cd venezuela-hospitalizados
   ```
2. Configura la cadena de conexión PostgreSQL. Por defecto el código busca la conexión `DefaultConnection`. Ejemplo (en `VzlaHospitalizados.Web/appsettings.json` o variables de entorno):
   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Host=localhost;Database=vzlahospitalizados_db;Username=postgres;Password=tu_clave_segura"
   }
   ```
   Alternativamente exporta la variable de entorno correspondiente o modifica el `appsettings.Development.json`.

3. Restaurar paquetes y compilar:
   ```bash
   dotnet restore
   dotnet build
   ```

4. Aplicar migraciones (si deseas crear/actualizar la base de datos desde la CLI):
   - Desde la carpeta del proyecto web:
     ```bash
     cd VzlaHospitalizados.Web
     dotnet ef database update
     ```
   (Asegúrate de tener instalado `dotnet-ef` o utiliza Visual Studio/IDE para aplicar migraciones.)

5. Ejecutar la aplicación:
   ```bash
   # desde la raíz de la solución
   dotnet run --project VzlaHospitalizados.Web
   # o
   cd VzlaHospitalizados.Web
   dotnet run
   ```
   La aplicación servirá las páginas Razor (por defecto https://localhost:5001 si está habilitado HTTPS).

## Publicación
Hay un script `VzlaHospitalizados.Web/publish.sh` incluido para despliegues simples; revísalo y adáptalo a tu entorno/host. También puedes publicar con:
```bash
dotnet publish VzlaHospitalizados.Web -c Release -o ./publish
```

## Notas de seguridad y operación
- El área de administración está protegida por autenticación basada en cookies (ver `Program.cs`: rutas `/Admin/*`).
- Los datos publicados se consolidan manualmente: confirmar siempre con las fuentes locales antes de tomar decisiones críticas.
- No vinculado oficialmente a instituciones gubernamentales; es una iniciativa civil.

## Cómo contribuir
- Abre un issue si encuentras un bug o propones una mejora.
- Para cambios de código: crea una rama, realiza commits claros y abre un Pull Request.
- Si vas a modificar la base de datos, añade/actualiza migraciones de EF y documenta el cambio.

## Créditos
Propietario y responsables del dominio: Nelson Ochoa / Antonio Ortiz (ex-miembros de la familia MI CASA EAP). El dominio original `micasaeap.com` fue reutilizado como parte de esta iniciativa cívica y solidaria. Más contexto en `VzlaHospitalizados.Web/Pages/acercade.cshtml`.

## Licencia
Consulta el archivo `LICENSE` incluido en este repositorio para los términos completos.

---
Si quieres, puedo:
- Añadir ejemplos concretos de variables de entorno o un archivo .env de ejemplo.
- Crear un archivo de configuración de despliegue para Docker o un `docker-compose.yml`.
- Redactar un CONTRIBUTING.md con plantillas de PR/Issue.
