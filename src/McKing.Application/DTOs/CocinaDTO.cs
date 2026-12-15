using McKing.Application.Enums;
namespace McKing.Application.DTOs;

    public class CocinaItemResponseDTO
    {
    public int ProductoId { get; set; }
    public string ProductoNombre { get; set; } = string.Empty;
    public EstacionCocina Estacion { get; set; }
    public int Cantidad { get; set; }
    public string? Observaciones { get; set; }  
    }
    public class CocinaResponseDTO
    {
    public long Id { get; set; }
    public int NumeroRetiro { get; set; }
    public EstadoPedido Estado { get; set; }
    //post api pedido
    public CanalVenta Canal { get; set; }
    public TipoConsumo TipoConsumo { get; set; }
    public string? NombreCliente { get; set; }
    public List<CocinaItemResponseDTO> Items{get;set;}=[];
    }