using MilesCarRental.API.Extensiones;
using MilesCarRental.Infrastructure.Data;
using MilesCarRental.Infrastructure.Data.Seed;
using System.Reflection;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddApplicationServices(builder.Configuration);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new()
    {
        Title = "Miles Car Rental API",
        Version = "v1",
        Description = "Sistema de búsqueda de vehículos Miles Car Rental."
    });
    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    if (File.Exists(xmlPath)) c.IncludeXmlComments(xmlPath);
});

var app = builder.Build();

// Migraciones + seed
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await DatabaseSeeder.SeedAsync(db);
}

// Manejo global de errores
app.UseExceptionHandler(exceptionHandlerApp =>
{
    exceptionHandlerApp.Run(async context =>
    {
        var exception = context.Features
            .Get<Microsoft.AspNetCore.Diagnostics.IExceptionHandlerFeature>()?.Error;

        context.Response.ContentType = "application/json";

        var (statusCode, mensaje) = exception switch
        {
            KeyNotFoundException ex => (404, ex.Message),
            InvalidOperationException ex => (400, ex.Message),
            _ => (500, "Ocurrió un error interno en el servidor.")
        };

        context.Response.StatusCode = statusCode;
        await context.Response.WriteAsJsonAsync(new { mensaje });
    });
});

// ? Estos dos deben ir ANTES de Swagger
app.UseDefaultFiles();  // sirve index.html en la raíz
app.UseStaticFiles();   // habilita wwwroot

app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Miles Car Rental v1");
    c.RoutePrefix = "swagger"; // ? Swagger ahora en /swagger
});

app.MapControllers();

app.Run();