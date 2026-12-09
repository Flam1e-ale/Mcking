using McKing.Application.DTOs;
using McKing.Application.Enums;
namespace McKing.Application.Contratos;

    public interface IPedidoService
    {
        //toma pedido lo valida y congela el precio y lo deja en prendiente de pago
    PedidoCreadoResponseDTO Crear(CrearPedidoRequestDTO request);

    IReadOnlyList<PedidoResumenResponseDTO> Listar(EstadoPedido? estado);

    PedidoDetalleResponseDto ObtenerDetalle(long id);
    //registra el pago Y pasa el pedido a confirmado 
    PagoResultResponseDto RegistrarPago(long id, PagoRequestDTO request);

    PedidoResumenResponseDTO TomarEnPreparacion(long id);

    PedidoResumenResponseDTO MarcarListo(long id);

    PedidoResumenResponseDTO RegistrarEntrega(long id);

    PedidoResumenResponseDTO Cancelar(long id);
    }
