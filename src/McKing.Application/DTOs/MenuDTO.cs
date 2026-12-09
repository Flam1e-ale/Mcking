using McKing.Application.Enums;
namespace McKing.Application.DTOs;

    public class CategoriaResponseDTO
    {
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string? Descripcion { get; set; }
    public int Orden { get; set; }
    }
    public class ComboConponenteResponseDTO
    {
    public int ProductoId { get; set; }
    public string ProductoNombre { get; set; } = string.Empty;
    public int Cantidad { get; set; }
    }
    public class MenuProductoResponseDTO
    {
     public int Id { get; set; }
    public int CategoriaId { get; set; }
    public string CategoriaNombre { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public string? Descripcion { get; set; }
    public decimal Precio { get; set; }
    public bool EsCombo { get; set; }
    public bool Disponible { get; set; }
    public EstacionCocina Estacion { get; set; }
    public int TiempoPreparacionMin { get; set; }
    public List<ComboConponenteResponseDTO>Componentes{get;set;}=[];
    }
    public class DisponibilidadRequestDTO
    {
    public bool Disponible{get;set;}
    }