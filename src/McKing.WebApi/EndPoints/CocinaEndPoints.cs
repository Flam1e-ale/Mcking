using Microsoft.AspNetCore.Mvc;
using McKing.Application.Contratos;
namespace McKing.WebApi.Endpoints;
public static class CocinaEndpoints
{
    public static IEndpointRouteBuilder MapCocinaEndpoints(this IEndpointRouteBuilder app)
    {
        var grupo=app.MapGroup("/api/cocina").WithTags("Cocina(KDS)");

        grupo.MapGet("/cola",([FromServices]ICocinaService servicio)=>
                Results.Ok(servicio.ObtenerCola()))
            .WithSummary("Comandas a preparar, FIFO por hora de pago, con estación y observaciones por ítem");
        return app;
    }
}