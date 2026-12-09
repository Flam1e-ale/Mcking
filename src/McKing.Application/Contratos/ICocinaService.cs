using McKing.Application.DTOs;
using McKing.Application.Enums;
namespace McKing.Application.Contratos;

    public interface ICocinaService
    {
        //comidas Pagadas a pagar 
        IReadOnlyList<CocinaResponseDTO>ObtenerCola();
    }
