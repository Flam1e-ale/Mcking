using McKing.Application.Enums;
namespace McKing.Application.DTOs;

    //entrada
    public class PedidoItemRequestDTO
    {
    public int ProductoId { get; set; }
    public int Cantidad { get; set; }
    public string? Observaciones { get; set; }  
    }
    public class CrearPedidoRequestDTO
{
    public CanalVenta Canal { get; set; }
    public TipoConsumo? TipoConsumo { get; set; }
    public string? NombreCliente { get; set; }
    public List<PedidoItemRequestDTO>? Items { get; set; }
}
public class PagoRequestDTO
{
    public MedioPago MedioPago { get; set; }
    public decimal? MontoRecibido { get; set; }
}
//salida
public class PedidoItemResponseDTO
{
     public long Id { get; set; }
    public int ProductoId { get; set; }
    public string ProductoNombre { get; set; } = string.Empty;
    public int Cantidad { get; set; }
    public decimal PrecioUnitario { get; set; }
    public decimal Subtotal { get; set; }
    public string? Observaciones { get; set; }
    public EstacionCocina Estacion { get; set; }

}
public class PedidoCreadoResponseDTO
{
    public long Id { get; set; }
    public int NumeroRetiro { get; set; }
    public EstadoPedido Estado { get; set; }
    public CanalVenta Canal { get; set; }
    public TipoConsumo TipoConsumo { get; set; }
    public string? NombreCliente { get; set; }
    public decimal Total { get; set; }
    public List<PedidoItemResponseDTO> Items { get; set; } = [];
}
public class PedidoResumenResponseDTO
{
    public long Id { get; set; }
    public int NumeroRetiro { get; set; }
    public EstadoPedido Estado { get; set; }
    public CanalVenta Canal { get; set; }
    public TipoConsumo TipoConsumo { get; set; }
    public string? NombreCliente { get; set; }
    public decimal Total { get; set; }
    public DateTime FechaCreacion { get; set; }
    public DateTime FechaActualizacion { get; set; }   
}
public class PagoResponseDTO
{
    public long Id { get; set; }
    public MedioPago MedioPago { get; set; }
    public decimal Monto { get; set; }
    public decimal MontoRecibido { get; set; }
    public decimal Vuelto { get; set; }
    public DateTime FechaPago { get; set; }    
}
public class HistorialEstadoResponseDto
{
    public long Id { get; set; }
    public EstadoPedido? EstadoAnterior { get; set; }
    public EstadoPedido EstadoNuevo { get; set; }
    public DateTime Fecha { get; set; }
}
public class PedidoDetalleResponseDto
{
    public PedidoResumenResponseDTO Pedido { get; set; } = null!;
    public List<PedidoItemResponseDTO> Items { get; set; } = [];
    public PagoResponseDTO? Pago { get; set; }
    public List<HistorialEstadoResponseDto> Historial { get; set; } = [];
    public List<EstadoPedido> EstadosPosibles { get; set; } = [];
}
public class PagoResultResponseDto
{
    public long PedidoId { get; set; }
    public int NumeroRetiro { get; set; }
    public EstadoPedido Estado { get; set; }
    public MedioPago MedioPago { get; set; }
    public decimal Monto { get; set; }
    public decimal MontoRecibido { get; set; }
    public decimal Vuelto { get; set; }
}