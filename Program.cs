using EmpleadosCrud.Data;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);

// ───────────────────────── Inyección de dependencias ─────────────────────────

builder.Services.AddControllersWithViews();

// Errores en formato ProblemDetails (JSON) con títulos en español
builder.Services.AddProblemDetails(options =>
    options.CustomizeProblemDetails = context =>
    {
        if (context.ProblemDetails is ValidationProblemDetails validation)
        {
            validation.Title = "La solicitud contiene datos inválidos.";
        }
        else if (context.ProblemDetails.Status == StatusCodes.Status500InternalServerError)
        {
            context.ProblemDetails.Title = "Error interno del servidor";
            context.ProblemDetails.Detail = "Ocurrió un error inesperado. Intente de nuevo más tarde.";
        }
    });

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("No se encontró la cadena de conexión 'DefaultConnection'.");

builder.Services.AddScoped<IEmpleadoRepository>(_ => new EmpleadoRepository(connectionString));

// ───────────────────────────── Pipeline HTTP ─────────────────────────────────

var app = builder.Build();

// Detrás de un proxy (Render, Docker): respetar el esquema HTTPS original
var forwardedOptions = new ForwardedHeadersOptions
{
    ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto
};
forwardedOptions.KnownIPNetworks.Clear();
forwardedOptions.KnownProxies.Clear();
app.UseForwardedHeaders(forwardedOptions);

app.UseExceptionHandler();
app.UseStatusCodePages();

if (!app.Environment.IsDevelopment())
{
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Empleados}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
