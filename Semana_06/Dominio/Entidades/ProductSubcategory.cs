namespace Semana_06.Dominio.Entidades;

public sealed class ProductSubcategory
{
    public int ProductSubcategoryId { get; set; }
    public int ProductCategoryId { get; set; }
    public string Name { get; set; } = string.Empty;
    public Guid Rowguid { get; set; }
    public DateTime ModifiedDate { get; set; }

    public ProductCategory ProductCategory { get; set; } = null!;
    public ICollection<Product> Products { get; set; } = new List<Product>();
}
