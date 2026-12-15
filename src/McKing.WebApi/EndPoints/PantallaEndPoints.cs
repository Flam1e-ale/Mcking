using McKing.Application.Contratos;
using McKing.Application.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace McKing.WebApi.Endpoints;

public static class PantallaEndPoints
{
    public static IEndpointRouteBuilder MapPantallaEndPoints(this IEndpointRouteBuilder app)
    {
        var grupo = app.MapGroup("/api/pantalla")
            .WithTags("Pantalla del cliente");

        grupo.MapGet("/", ([FromServices] IPantallaService servicio) =>
            Results.Ok(servicio.ObtenerPantalla()))
            .WithSummary("Columnas 'en preparación' y 'Listo para retirar'");

        grupo.MapGet("/Pedidos/{numeroRetiro:int}",
            (int numeroRetiro, [FromServices] IPantallaService servicio) =>
            {
                var estado = servicio.ObtenerEstado(numeroRetiro);

                return estado is null
                    ? Results.NotFound(new
                    {
                        error = $"No hay ningún pedido del día con el número de retiro {numeroRetiro}."
                    })
                    : Results.Ok(estado);
            })
            .WithSummary("Estado de un número de retiro del día, con mensaje para el cliente y minutos transcurridos");

        return app;
    }
}
