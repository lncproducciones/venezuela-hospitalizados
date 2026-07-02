var builder = WebApplication.CreateBuilder(args);

builder.Services.AddHttpClient();
builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new()
    {
        Title = "Personas Hospitalizadas tras los terremotos gemelos de 2026",
        Version = VzlaHospitalizados.Api.Cfg.CurrentVersion,
        Description = "by la familia MI CASA",
        Contact = new Microsoft.OpenApi.OpenApiContact
        {
            Name = "Nelson Ochoa",
            Email = "nrochoab@outlook.com",
            Url = new Uri("https://www.micasaeap.com")
        }
    });
});

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

app.MapOpenApi();
app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.UseCors();

app.Run();
