using Microsoft.EntityFrameworkCore;
using Semana_06.Dominio.Entidades;

namespace Semana_06.Infraestructura;

public sealed class AdventureWorksContext(DbContextOptions<AdventureWorksContext> options) : DbContext(options)
{
    public DbSet<ProductCategory> ProductCategories => Set<ProductCategory>();
    public DbSet<ProductSubcategory> ProductSubcategories => Set<ProductSubcategory>();
    public DbSet<Product> Products => Set<Product>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ProductCategory>(entity =>
        {
            entity.ToTable("ProductCategory", "Production");
            entity.HasKey(category => category.ProductCategoryId);
            entity.Property(category => category.ProductCategoryId).HasColumnName("ProductCategoryID");
            entity.Property(category => category.Name).HasMaxLength(50).IsRequired();
            entity.Property(category => category.Rowguid).HasColumnName("rowguid").HasDefaultValueSql("(newid())");
            entity.Property(category => category.ModifiedDate).HasDefaultValueSql("(getdate())");
        });

        modelBuilder.Entity<ProductSubcategory>(entity =>
        {
            entity.ToTable("ProductSubcategory", "Production");
            entity.HasKey(subcategory => subcategory.ProductSubcategoryId);
            entity.Property(subcategory => subcategory.ProductSubcategoryId).HasColumnName("ProductSubcategoryID");
            entity.Property(subcategory => subcategory.ProductCategoryId).HasColumnName("ProductCategoryID");
            entity.Property(subcategory => subcategory.Name).HasMaxLength(50).IsRequired();
            entity.Property(subcategory => subcategory.Rowguid).HasColumnName("rowguid").HasDefaultValueSql("(newid())");
            entity.Property(subcategory => subcategory.ModifiedDate).HasDefaultValueSql("(getdate())");

            entity.HasOne(subcategory => subcategory.ProductCategory)
                .WithMany(category => category.ProductSubcategories)
                .HasForeignKey(subcategory => subcategory.ProductCategoryId)
                .OnDelete(DeleteBehavior.NoAction);
        });

        modelBuilder.Entity<Product>(entity =>
        {
            entity.ToTable("Product", "Production");
            entity.HasKey(product => product.ProductId);
            entity.Property(product => product.ProductId).HasColumnName("ProductID");
            entity.Property(product => product.ProductSubcategoryId).HasColumnName("ProductSubcategoryID");

            entity.HasOne(product => product.ProductSubcategory)
                .WithMany(subcategory => subcategory.Products)
                .HasForeignKey(product => product.ProductSubcategoryId)
                .OnDelete(DeleteBehavior.NoAction);
        });
    }
}
