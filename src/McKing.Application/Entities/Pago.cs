using McKing.Application.Enums;

namespace McKing.Application.Entities;

public class Pago
{
    public long Id { get; set; }
    public long PedidoId { get; set; }
    public MedioPago MedioPago { get; set; }
    public decimal Monto { get; set; }
    public decimal MontoRecibido { get; set; }
    public decimal Vuelto { get; set; }
    public DateTime FechaPago { get; set; }
}
