using McKing.Application.DTOs;
namespace McKing.Application.Contratos;

    public interface IMenuService
    {
         IReadOnlyList<CategoriaResponseDTO> ObtenerCategorias();

            //Productos y combos
         IReadOnlyList<MenuProductoResponseDTO> ObtenerProductos(int? categoriaId, bool incluirNoDisponibles);
         MenuProductoResponseDTO ObtenerPorId(int id);
         //marcar producto disponible o sin stok
         void CambiarDisponibilidad(int id, bool disponible);
    }
