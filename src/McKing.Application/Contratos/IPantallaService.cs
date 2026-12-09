using McKing.Application.DTOs;
namespace McKing.Application.Contratos;

    public interface IPantallaService
    {
      PantallaResponseDTO ObtenerPantalla();  
      PedidoEstadoResponseDTO? ObtenerEstado(int numeroRetiro); 
    }
