using McKing.Application.DTOs;
using McKing.Application.Contratos;
namespace McKing.Application.Service;

    public sealed class CocinaService:ICocinaService
    {
        private readonly IPedidoRepository pedidos;
         public CocinaService(IPedidoRepository pedidos)
    {
        this.pedidos = pedidos;
    }
    public IReadOnlyList<CocinaResponseDTO> ObtenerCola() =>
        pedidos.ObtenerColaCocina()
            .Select(detalle => new CocinaResponseDTO
            {
                Id = detalle.Pedido.Id,
                NumeroRetiro = detalle.Pedido.NumeroRetiro,
                Estado = detalle.Pedido.Estado,
                Canal = detalle.Pedido.Canal,
                TipoConsumo = detalle.Pedido.TipoConsumo,
                NombreCliente = detalle.Pedido.NombreCliente,
                Items = detalle.Items
                    .Select(i => new CocinaItemResponseDTO
                    {
                        ProductoId = i.ProductoId,
                        ProductoNombre = i.ProductoNombre,
                        Estacion = i.Estacion,
                        Cantidad = i.Cantidad,
                        Observaciones = i.Observaciones
                    })
                    .ToList()
            }).ToList();
    }
