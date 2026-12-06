namespace Semana_06.Dominio.Entidades;

public sealed class Product
{
    public int ProductId { get; set; }
    public int? ProductSubcategoryId { get; set; }

    public ProductSubcategory? ProductSubcategory { get; set; }
}
