using McKing.Application.Contratos;
using McKing.Application.DTOs;
using McKing.Application.Entities;
using McKing.Application.Exceptions;
using McKing.Application.Repositories;
namespace McKing.Application.Service;

    public sealed class MenuService:IMenuService
    {
        private readonly IProductoRepository productos;
        public MenuService(IProductoRepository productos)
    {
        this.productos = productos;
    }
    public IReadOnlyList<CategoriaResponseDTO>ObtenerCategorias()=>
    productos.ObtenerCategorias()
    .Select(c => new CategoriaResponseDTO
    {
        Id = c.Id,
        Nombre = c.Nombre,
        Descripcion = c.Descripcion,
        Orden = c.Orden
    }).ToList();
    public IReadOnlyList<MenuProductoResponseDTO>ObtenerProductos(int? categoriaId, bool incluirNoDisponibles)
    {
        var lista=productos.ObtenerProductos(categoriaId, incluirNoDisponibles);

        var componentes=productos
            .ObtenerComponentes(lista.Where(p => p.EsCombo).Select(p => p.Id))
            .GroupBy(c => c.ComboId)
            .ToDictionary(
                g => g.Key,
                g => g.Select(c => new ComboConponenteResponseDTO
                {
                    ProductoId = c.ProductoId,
                    ProductoNombre = c.ProductoNombre,
                    Cantidad = c.Cantidad
    }).ToList());
    return lista
            .Select(p => Mapear(p, componentes.GetValueOrDefault(p.Id)))
            .ToList();
}
public MenuProductoResponseDTO ObtenerPorId(int id)
    {
        var producto = productos.ObtenerPorId(id)
            ?? throw AppException.NoExiste($"No existe un producto con id {id}.");
        
        var componentes = producto.EsCombo
            ? productos.ObtenerComponentes([id])
                .Select(c => new ComboConponenteResponseDTO
                {
                    ProductoId = c.ProductoId,
                    ProductoNombre = c.ProductoNombre,
                    Cantidad = c.Cantidad
                }).ToList()
            : [];

        return Mapear(producto, componentes);
    }
    public void CambiarDisponibilidad(int id, bool disponible)
    {
        if (!productos.CambiarDisponibilidad(id, disponible))
            throw AppException.NoExiste($"No existe un producto con id {id}.");
    }

    private static MenuProductoResponseDTO Mapear(Producto p, List<ComboConponenteResponseDTO>? componentes) =>
        new()
        {
            Id = p.Id,
            CategoriaId = p.CategoriaId,
            CategoriaNombre = p.CategoriaNombre,
            Nombre = p.Nombre,
            Descripcion = p.Descripcion,
            Precio = p.Precio,
            EsCombo = p.EsCombo,
            Disponible = p.Disponible,
            Estacion = p.Estacion,
            TiempoPreparacionMin = p.TiempoPreparacionMin,
            Componentes = componentes ?? []
        };
}
