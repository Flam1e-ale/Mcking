using McKing.Application.Contratos;
using McKing.Application.DTOs;
using McKing.Application.Repositories;
using McKing.Application.Exceptions;
using McKing.Application.Enums;
using McKing.Application.Entities;

namespace McKing.Application.Service;

    public sealed class PedidoService:IPedidoService
    {
         private readonly IPedidoRepository pedidos;
    private readonly IProductoRepository productos;
    private readonly IPagoRepository pagos;

    public PedidoService(IPedidoRepository pedidos, IProductoRepository productos, IPagoRepository pagos)
    {
        this.pedidos = pedidos;
        this.productos = productos;
        this.pagos = pagos;
    }
    public PedidoCreadoResponseDTO Crear(CrearPedidoRequestDTO request)
    {   
        //RN1
        if (request.Items is null || request.Items.Count == 0)
            throw AppException.Validacion("El pedido debe tener al menos un producto.");
        if (request.Items.Any(i => i.Cantidad < 1 || i.Cantidad > 20))
            throw AppException.Validacion("La cantidad de cada producto debe estar entre 1 y 20.");
        if (request.Items.Any(i => i.ProductoId <= 0))
            throw AppException.Validacion("El identificador de producto no es válido.");

        //RN2
        TipoConsumo tipoConsumo;
        if (request.Canal == CanalVenta.DriveThru)
        {
            tipoConsumo = TipoConsumo.ParaLlevar;
        }
        else
        {
            if (request.TipoConsumo is null)
                throw AppException.Validacion("Indique el tipo de consumo: Salon o ParaLlevar.");
            tipoConsumo = request.TipoConsumo.Value;
        }
         var ids = request.Items.Select(i => i.ProductoId).Distinct().ToList();
        var catalogo = productos.ObtenerPorIds(ids).ToDictionary(p => p.Id);

        var items = new List<PedidoItem>();
        var itemDtos = new List<PedidoItemResponseDTO>();
        decimal total = 0;//RN4
        foreach (var linea in request.Items)
        {
            //RN2
         if (!catalogo.TryGetValue(linea.ProductoId, out var producto))
                throw AppException.Validacion($"El producto con id {linea.ProductoId} no existe en el menú.");
            if (!producto.Disponible)
                throw AppException.Validacion($"El producto '{producto.Nombre}' no está disponible por falta de stock.");
                var precioUnitario = producto.Precio;//RN3
                var subtotal = linea.Cantidad * precioUnitario;
                total += subtotal;
                var observacion = string.IsNullOrWhiteSpace(linea.Observaciones) ? null : linea.Observaciones.Trim();

            items.Add(new PedidoItem
            {
                ProductoId = producto.Id,
                ProductoNombre = producto.Nombre,
                Cantidad = linea.Cantidad,
                PrecioUnitario = precioUnitario,
                Subtotal = subtotal,
                Observaciones = observacion,
                Estacion = producto.Estacion
            });
            itemDtos.Add(new PedidoItemResponseDTO
            {
                ProductoId = producto.Id,
                ProductoNombre = producto.Nombre,
                Cantidad = linea.Cantidad,
                PrecioUnitario = precioUnitario,
                Subtotal = subtotal,
                Observaciones = observacion,
                Estacion = producto.Estacion
            });
        }
        var pedido = new Pedido
        {
            Canal = request.Canal,
            TipoConsumo = tipoConsumo,
            Estado = EstadoPedido.PendientePago,
            NombreCliente = string.IsNullOrWhiteSpace(request.NombreCliente) ? null : request.NombreCliente.Trim(),
            Total = total
        };
        var (id, numeroRetiro) = pedidos.Crear(pedido, items);

        return new PedidoCreadoResponseDTO
        {
            Id = id,
            NumeroRetiro = numeroRetiro,
            Estado = EstadoPedido.PendientePago,
            Canal = request.Canal,
            TipoConsumo = tipoConsumo,
            NombreCliente = pedido.NombreCliente,
            Total = total,
            Items = itemDtos
        };
    }
    public IReadOnlyList<PedidoResumenResponseDTO> Listar(EstadoPedido? estado) =>
        pedidos.ListarDelDia(estado).Select(MapearResumen).ToList();
        public PedidoDetalleResponseDto ObtenerDetalle(long id)
    {
        var detalle = pedidos.ObtenerDetalle(id)
            ?? throw AppException.NoExiste($"No existe un pedido con id {id}.");

        return new PedidoDetalleResponseDto
        {
            Pedido = MapearResumen(detalle.Pedido),
            Items = detalle.Items.Select(i => new PedidoItemResponseDTO
            {
                Id = i.Id,
                ProductoId = i.ProductoId,
                ProductoNombre = i.ProductoNombre,
                Cantidad = i.Cantidad,
                PrecioUnitario = i.PrecioUnitario,
                Subtotal = i.Subtotal,
                Observaciones = i.Observaciones,
                Estacion = i.Estacion
            }).ToList(),
            Pago = detalle.Pago is null
                ? null
                : new PagoResponseDTO
                {
                    Id = detalle.Pago.Id,
                    MedioPago = detalle.Pago.MedioPago,
                    Monto = detalle.Pago.Monto,
                    MontoRecibido = detalle.Pago.MontoRecibido,
                    Vuelto = detalle.Pago.Vuelto,
                    FechaPago = detalle.Pago.FechaPago
                },
            Historial = detalle.Historial.Select(h => new HistorialEstadoResponseDto
            {
                Id = h.Id,
                EstadoAnterior = h.EstadoAnterior,
                EstadoNuevo = h.EstadoNuevo,
                Fecha = h.Fecha
            }).ToList(),
            EstadosPosibles = EstadoPedidoFla.Siguientes(detalle.Pedido.Estado).ToList()
        };
    }

     public PagoResultResponseDto RegistrarPago(long id, PagoRequestDTO request)
    {
        var pedido = RequerirPedido(id);
            //RN7
         if (pedido.Estado != EstadoPedido.PendientePago)
            throw AppException.Conflicto(
                $"El pedido no está pendiente de pago (estado actual: '{pedido.Estado}'). El pago se registra una sola vez.");
        //Rn8
        decimal montoRecibido;
        if (request.MedioPago == MedioPago.Efectivo)
        {
            if (request.MontoRecibido is null || request.MontoRecibido <= 0)
                throw AppException.Validacion("Para pagar en efectivo debe informar el monto recibido.");
            if (request.MontoRecibido < pedido.Total)
                throw AppException.Validacion(
                    $"El monto recibido es insuficiente: total {pedido.Total:0.00}, recibido {request.MontoRecibido:0.00}.");
            montoRecibido = request.MontoRecibido.Value;
        }
        else
        {
            montoRecibido = pedido.Total;
        }

        var vuelto = request.MedioPago == MedioPago.Efectivo ? montoRecibido - pedido.Total : 0m;

        var pago = new Pago
        {
            PedidoId = id,
            MedioPago = request.MedioPago,
            Monto = pedido.Total,
            MontoRecibido = montoRecibido,
            Vuelto = vuelto
        };
        //RN13
         if (!pagos.Registrar(pago))
            throw AppException.Conflicto("El pedido cambió de estado mientras se procesaba el pago. Reconsulte el estado e intente nuevamente.");

        return new PagoResultResponseDto
        {
            PedidoId = id,
            NumeroRetiro = pedido.NumeroRetiro,
            Estado = EstadoPedido.Confirmado,
            MedioPago = request.MedioPago,
            Monto = pedido.Total,
            MontoRecibido = montoRecibido,
            Vuelto = vuelto
        };
    }
     public PedidoResumenResponseDTO TomarEnPreparacion(long id) => Transicionar(id, EstadoPedido.EnPreparacion);

    public PedidoResumenResponseDTO MarcarListo(long id) => Transicionar(id, EstadoPedido.Listo);

    public PedidoResumenResponseDTO RegistrarEntrega(long id) => Transicionar(id, EstadoPedido.Entregado);

    public PedidoResumenResponseDTO Cancelar(long id) => Transicionar(id, EstadoPedido.Cancelado);
    private PedidoResumenResponseDTO Transicionar(long id, EstadoPedido nuevo)
    {
        var pedido = RequerirPedido(id);
        // maquina de estados (RN09, RN10, RN11): rechaza saltos y cancelaciones en preparacion
        EstadoPedidoFla.Validar(pedido.Estado, nuevo);
        //RN13
        if (!pedidos.CambiarEstado(id, pedido.Estado, nuevo))
            throw AppException.Conflicto("Otro puesto actualizó este pedido al mismo tiempo. Reconsulte el estado e intente nuevamente.");

        var actualizado = pedidos.ObtenerPorId(id)!;
        return MapearResumen(actualizado);

    }

     private Pedido RequerirPedido(long id) =>
        pedidos.ObtenerPorId(id) ?? throw AppException.NoExiste($"No existe un pedido con id {id}.");

    private static PedidoResumenResponseDTO MapearResumen(Pedido p) =>
        new()
        {
            Id = p.Id,
            NumeroRetiro = p.NumeroRetiro,
            Estado = p.Estado,
            Canal = p.Canal,
            TipoConsumo = p.TipoConsumo,
            NombreCliente = p.NombreCliente,
            Total = p.Total,
            FechaCreacion = p.FechaCreacion,
            FechaActualizacion = p.FechaActualizacion
        };
}
