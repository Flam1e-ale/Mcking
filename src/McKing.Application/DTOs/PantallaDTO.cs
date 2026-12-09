using McKing.Application.Enums;
namespace McKing.Application.DTOs;

    public class PedidoPantallaItemResponseDTO
    {
    public int NumeroRetiro { get; set; }
    public string? NombreCliente { get; set; }
    public CanalVenta Canal { get; set; }
    public EstadoPedido Estado { get; set; }
    public long SegundosTranscurridos { get; set; }
    }
public class PantallaResponseDTO
{
    public List<PedidoPantallaItemResponseDTO> EnPreparacion { get; set; } = [];
    public List<PedidoPantallaItemResponseDTO> ListosParaRetirar { get; set; } = [];
}
public class PedidoEstadoResponseDTO
{
    public int NumeroRetiro { get; set; }
    public EstadoPedido Estado { get; set; }
    public string Mensaje { get; set; } = string.Empty;
    public CanalVenta Canal { get; set; }
    public string? NombreCliente { get; set; }
    public long SegundosTranscurridos { get; set; }
    public int MinutosTranscurridos { get; set; }
}
