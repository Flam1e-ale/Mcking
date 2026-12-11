using McKing.Application.Contratos;
using McKing.Application.DTOs;
using McKing.Application.Enums;
using McKing.Application.ReadModels;
using McKing.Application.Repositories;

namespace McKing.Application.Service;

    public sealed class PantallaService:IPantallaService
    {
    private readonly IPedidoRepository pedidos;

    public PantallaService(IPedidoRepository pedidos)
    {
        this.pedidos = pedidos;
    }
    public PantallaResponseDTO ObtenerPantalla()
    {
        var filas = pedidos.ObtenerPantalla();

        var preparacion = filas
            .Where(f => f.Estado is EstadoPedido.Confirmado or EstadoPedido.EnPreparacion)
            .OrderBy(f => f.NumeroRetiro)
            .Select(MapearItem)
            .ToList();
            //nose
            var listos = filas
            .Where(f => f.Estado == EstadoPedido.Listo)
            .OrderByDescending(f => f.FechaActualizacion)
            .ThenByDescending(f => f.NumeroRetiro)
            .Select(MapearItem)
            .ToList();

            return new PantallaResponseDTO
        {
            EnPreparacion = preparacion,
            ListosParaRetirar = listos
        };
    }
    public PedidoEstadoResponseDTO? ObtenerEstado(int numeroRetiro)
    {
        var fila = pedidos.ObtenerPorNumeroRetiro(numeroRetiro);
        if (fila is null) return null;

        return new PedidoEstadoResponseDTO
        {
            NumeroRetiro = fila.NumeroRetiro,
            Estado = fila.Estado,
            Mensaje = Mensaje(fila.Estado, fila.Canal),
            Canal = fila.Canal,
            NombreCliente = fila.NombreCliente,
            SegundosTranscurridos = fila.SegundosTranscurridos,
            MinutosTranscurridos = (int)Math.Ceiling(fila.SegundosTranscurridos / 60.0)
        };
    }    private static PedidoPantallaItemResponseDTO MapearItem(PedidoPantalla f) =>
        new()
        {
            NumeroRetiro = f.NumeroRetiro,
            NombreCliente = f.NombreCliente,
            Canal = f.Canal,
            Estado = f.Estado,
            SegundosTranscurridos = f.SegundosTranscurridos
        };

     private static string Mensaje(EstadoPedido estado, CanalVenta canal) => estado switch
    {
        EstadoPedido.PendientePago => canal == CanalVenta.Totem
            ? "Tu pedido está pendiente de pago. Si elegiste efectivo, acercate a la caja."
            : "Tu pedido está pendiente de pago.",
        EstadoPedido.Confirmado => "¡Recibimos tu pedido! En breve comienza a prepararse.",
        EstadoPedido.EnPreparacion => "Estamos preparando tu pedido.",
        EstadoPedido.Listo => canal == CanalVenta.DriveThru
            ? "¡Tu pedido está listo! Avanzá a la ventanilla de entrega."
            : "¡Tu pedido está listo! Retiralo en el mostrador de entrega.",
        EstadoPedido.Entregado => "Pedido entregado. ¡Que lo disfrutes!",
        EstadoPedido.Cancelado => "Tu pedido fue cancelado.",
        _ => string.Empty
    };
    }