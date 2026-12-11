using McKing.Application.Contratos;
using McKing.Application.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace McKing.WebApi.Endpoints;
public static class PantallaEndPoints
{
  public static IEndpointRouteBuilder MapPantallaEndPoints(this IEndpointRouteBuilder app) 
  {
  var grupo = app.MapGroup("/api/pantalla").WithTags("Pantalla");

grupo.MapGet ("/Pantalla", ([FromServices] IPantallaService servicio) =>
Results.Ok(servicio.ObtenerPantalla))
.WithSummary("pantallita");


grupo.Map.Get("/")
}
}
