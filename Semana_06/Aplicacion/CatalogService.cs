using Microsoft.EntityFrameworkCore;
using Semana_06.Dominio.Entidades;
using Semana_06.Infraestructura;

namespace Semana_06.Aplicacion;

public sealed class CatalogService(AdventureWorksContextFactory contextFactory)
{
    public async Task<List<ProductCategory>> GetCategoriesAsync(CancellationToken cancellationToken = default)
    {
        await using var context = contextFactory.Create();
        return await context.ProductCategories
            .AsNoTracking()
            .OrderBy(category => category.Name)
            .ToListAsync(cancellationToken);
    }

    public async Task<List<SubcategoryListItem>> GetSubcategoriesAsync(CancellationToken cancellationToken = default)
    {
        await using var context = contextFactory.Create();
        return await context.ProductSubcategories
            .AsNoTracking()
            .OrderBy(subcategory => subcategory.Name)
            .Select(subcategory => new SubcategoryListItem(
                subcategory.ProductSubcategoryId,
                subcategory.Name,
                subcategory.ProductCategoryId,
                subcategory.ProductCategory.Name))
            .ToListAsync(cancellationToken);
    }

    public async Task AddCategoryAsync(string name, CancellationToken cancellationToken = default)
    {
        await using var context = contextFactory.Create();
        context.ProductCategories.Add(new ProductCategory { Name = name });
        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateCategoryAsync(int id, string name, CancellationToken cancellationToken = default)
    {
        await using var context = contextFactory.Create();
        var category = await context.ProductCategories.FindAsync([id], cancellationToken)
            ?? throw new InvalidOperationException("La categoría seleccionada ya no existe.");
        category.Name = name;
        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteCategoryAsync(int id, CancellationToken cancellationToken = default)
    {
        await using var context = contextFactory.Create();
        var category = await context.ProductCategories.FindAsync([id], cancellationToken)
            ?? throw new InvalidOperationException("La categoría seleccionada ya no existe.");
        context.ProductCategories.Remove(category);
        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task AddSubcategoryAsync(string name, int categoryId, CancellationToken cancellationToken = default)
    {
        await using var context = contextFactory.Create();
        context.ProductSubcategories.Add(new ProductSubcategory { Name = name, ProductCategoryId = categoryId });
        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateSubcategoryAsync(int id, string name, int categoryId, CancellationToken cancellationToken = default)
    {
        await using var context = contextFactory.Create();
        var subcategory = await context.ProductSubcategories.FindAsync([id], cancellationToken)
            ?? throw new InvalidOperationException("La subcategoría seleccionada ya no existe.");
        subcategory.Name = name;
        subcategory.ProductCategoryId = categoryId;
        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteSubcategoryAsync(int id, CancellationToken cancellationToken = default)
    {
        await using var context = contextFactory.Create();
        var subcategory = await context.ProductSubcategories.FindAsync([id], cancellationToken)
            ?? throw new InvalidOperationException("La subcategoría seleccionada ya no existe.");
        context.ProductSubcategories.Remove(subcategory);
        await context.SaveChangesAsync(cancellationToken);
    }
}
