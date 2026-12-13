using McKing.Application.Contratos;
using McKing.Application.DTOs;
using Microsoft.AspNetCore.Mvc;
using McKing.Application.Enums;

namespace McKing.WebApi.Endpoints;
public static class PedidosEndpoints
{
    public static IEndpointRouteBuilder MapPedidosEndpoints(this IEndpointRouteBuilder app)
    {
        var grupo = app.MapGroup("/api/pedidos").WithTags("Pedidos");

        grupo.MapPost("/", (CrearPedidoRequestDTO? request, [FromServices] IPedidoService servicio) =>
            {
                if (request is null)
                    return Results.BadRequest(new { error = "Falta el cuerpo de la solicitud." });
                if (request.Items is null || request.Items.Count == 0)
                    return Results.BadRequest(new { error = "El pedido debe tener al menos un producto." });
                if (request.Items.Any(i => i.Cantidad < 1 || i.Cantidad > 20))
                    return Results.BadRequest(new { error = "La cantidad de cada producto debe estar entre 1 y 20." });
                if (request.Items.Any(i => i.ProductoId <= 0))
                    return Results.BadRequest(new { error = "El identificador de producto no es válido." });

                var creado = servicio.Crear(request);
                return Results.Created($"/api/pedidos/{creado.Id}", creado);
            })
            .WithSummary("Toma un pedido (PendientePago) y asigna el número de retiro");

        grupo.MapGet("/", (string? estado, [FromServices] IPedidoService servicio) =>
            {
                EstadoPedido? filtro = null;
                if (!string.IsNullOrWhiteSpace(estado))
                {
                    if (!Enum.TryParse<EstadoPedido>(estado, ignoreCase: true, out var valor))
                        return Results.BadRequest(new { error = $"Estado no válido: '{estado}'." });
                    filtro = valor;
                }

                return Results.Ok(servicio.Listar(filtro));
            })
            .WithSummary("Pedidos del día, con filtro opcional por estado");

        grupo.MapGet("/{id:long}", (long id, [FromServices] IPedidoService servicio) =>
                Results.Ok(servicio.ObtenerDetalle(id)))
            .WithSummary("Detalle: ítems, pago, historial y próximos estados posibles");

        grupo.MapPost("/{id:long}/pago", (long id, PagoRequestDTO? request, [FromServices] IPedidoService servicio) =>
            {
                if (request is null)
                    return Results.BadRequest(new { error = "Falta el cuerpo de la solicitud: se espera el medio de pago y, en efectivo, el monto recibido." });

                var resultado = servicio.RegistrarPago(id, request);
                return Results.Ok(resultado);
            })
            .WithSummary("Registra el pago y confirma el pedido (PendientePago → Confirmado)");

        grupo.MapPost("/{id:long}/preparacion", (long id, [FromServices] IPedidoService servicio) =>
                Results.Ok(servicio.TomarEnPreparacion(id)))
            .WithSummary("La cocina toma la comanda (Confirmado → EnPreparacion)");

        grupo.MapPost("/{id:long}/listo", (long id, [FromServices] IPedidoService servicio) =>
                Results.Ok(servicio.MarcarListo(id)))
            .WithSummary("Pedido armado y listo para retirar (EnPreparacion → Listo)");

        grupo.MapPost("/{id:long}/entrega", (long id, [FromServices] IPedidoService servicio) =>
                Results.Ok(servicio.RegistrarEntrega(id)))
            .WithSummary("Entrega al cliente (Listo → Entregado)");

        grupo.MapPost("/{id:long}/cancelacion", (long id, [FromServices] IPedidoService servicio) =>
                Results.Ok(servicio.Cancelar(id)))
            .WithSummary("Cancela el pedido antes de que empiece la preparación (→ Cancelado)");

        return app;
    }
}
