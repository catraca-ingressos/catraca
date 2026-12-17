using Catalogo.Api.Persistence;

using Microsoft.Extensions.Logging.Abstractions;

using Npgsql;

using Testcontainers.PostgreSql;

namespace Catalogo.Tests;

public class CatalogSeederTests : IAsyncLifetime
{
    private readonly PostgreSqlContainer _container = new PostgreSqlBuilder("postgres:17-alpine").Build();

    public Task InitializeAsync() => _container.StartAsync();

    public Task DisposeAsync() => _container.DisposeAsync().AsTask();

    [Fact]
    public async Task Running_the_seed_twice_does_not_duplicate_anything()
    {
        await using var dataSource = NpgsqlDataSource.Create(_container.GetConnectionString());
        var seeder = new CatalogSeeder(dataSource, NullLogger<CatalogSeeder>.Instance);

        await seeder.SeedAsync(CancellationToken.None);
        await seeder.SeedAsync(CancellationToken.None);

        Assert.Equal(1, await CountAsync(dataSource, "events"));
        Assert.Equal(2, await CountAsync(dataSource, "sectors"));
        Assert.Equal(1_000, await CountAsync(dataSource, "seats"));
    }

    private static async Task<long> CountAsync(NpgsqlDataSource dataSource, string table)
    {
        await using var command = dataSource.CreateCommand($"select count(*) from {table}");
        return (long)(await command.ExecuteScalarAsync())!;
    }
}