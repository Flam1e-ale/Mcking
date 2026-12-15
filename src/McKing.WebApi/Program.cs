using System.Text.Json.Serialization;
using McKing.Application.Exceptions;
using McKing.Application.Contratos;
using McKing.Application.Service;
using McKing.Persistence;
using McKing.WebApi.Endpoints;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("McKing")
    ?? throw new InvalidOperationException("Falta la cadena de conexión 'ConnectionStrings:McKing'.");

builder.Services.AddPersistence(connectionString);

builder.Services.AddScoped<IPedidoService, PedidoService>();
builder.Services.AddScoped<IMenuService, MenuService>();
builder.Services.AddScoped<ICocinaService, CocinaService>();
builder.Services.AddScoped<IPantallaService, PantallaService>();


// Minimal API: los enums viajan como texto en JSON ("EnPreparacion" en lugar de 2).
builder.Services.ConfigureHttpJsonOptions(o => o.SerializerOptions.Converters.Add(new JsonStringEnumConverter()));

builder.Services.AddOpenApi();

var app = builder.Build();



app.MapOpenApi();
app.UseExceptionHandler(errorApp =>
{
    errorApp.Run(async context =>
    {
        var exception = context.Features
            .Get<Microsoft.AspNetCore.Diagnostics.IExceptionHandlerFeature>()
            ?.Error;

        if (exception is AppException appException)
        {
            context.Response.StatusCode = appException.StatusCode;
            context.Response.ContentType = "application/json";

            await context.Response.WriteAsJsonAsync(new
            {
                error = appException.Message
            });

            return;
        }

        context.Response.StatusCode = 500;
        context.Response.ContentType = "application/json";

        await context.Response.WriteAsJsonAsync(new
        {
            error = "Ocurrió un error interno en el servidor."
        });
    });
});
app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint("/openapi/v1.json", "McKing API v1");
    options.DocumentTitle = "McKing API";
});

app.MapGet("/", () => Results.Redirect("/swagger")).ExcludeFromDescription();

// TODO: mapear los grupos de endpoints (ver README, sección 9). Ejemplo:
app.MapMenuEndpoints();
app.MapPedidosEndpoints();
app.MapCocinaEndpoints();
app.MapPantallaEndPoints();

app.Run();
