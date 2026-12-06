using Microsoft.EntityFrameworkCore;

namespace Semana_06.Infraestructura;

public sealed class AdventureWorksContextFactory
{
    private readonly DbContextOptions<AdventureWorksContext> _options;

    public AdventureWorksContextFactory(string connectionString)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(connectionString);
        _options = new DbContextOptionsBuilder<AdventureWorksContext>()
            .UseSqlServer(connectionString)
            .Options;
    }

    public AdventureWorksContext Create() => new(_options);
}
