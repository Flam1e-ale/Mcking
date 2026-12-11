
using McKing.Application.Contratos;
using McKing.Application.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace McKing.WebApi.Endpoints;

public static class MenuEndpoints
{
    public static IEndpointRouteBuilder MapMenuEndpoints(this IEndpointRouteBuilder app)
    {
        var grupo = app.MapGroup("/api/menu").WithTags("Menú");

        grupo.MapGet("/categorias", ([FromServices] IMenuService servicio) =>
                Results.Ok(servicio.ObtenerCategorias()))
            .WithSummary("Categorías del menú");

        grupo.MapGet("/productos",
                (int? categoriaId, bool? incluirNoDisponibles, [FromServices] IMenuService servicio) =>
                Results.Ok(servicio.ObtenerProductos(categoriaId, incluirNoDisponibles ?? false)))
            .WithSummary("Productos y combos (solo disponibles salvo incluirNoDisponibles=true)");

        grupo.MapGet("/productos/{id:int}", (int id, [FromServices] IMenuService servicio) =>
                Results.Ok(servicio.ObtenerPorId(id)))
            .WithSummary("Detalle de un producto, con sus componentes si es combo");

        grupo.MapPut("/productos/{id:int}/disponibilidad",
                (int id, DisponibilidadRequestDTO? request, [FromServices] IMenuService servicio) =>
                {
                    if (request is null)
                        return Results.BadRequest(new { error = "Falta el cuerpo de la solicitud: se espera { \"disponible\": true|false }." });

                    servicio.CambiarDisponibilidad(id, request.Disponible);
                    return Results.NoContent();
                })
            .WithSummary("Marca un producto disponible o sin stock");

        return app;
    }
}