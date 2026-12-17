using Catalogo.Api.Persistence;

using Npgsql;

using Testcontainers.PostgreSql;

namespace Catalogo.Tests;

public sealed class PostgresFixture : IAsyncLifetime
{
    private readonly PostgreSqlContainer _container = new PostgreSqlBuilder("postgres:17-alpine").Build();

    public string ConnectionString => _container.GetConnectionString();

    public NpgsqlDataSource DataSource { get; private set; } = null!;

    public async Task InitializeAsync()
    {
        await _container.StartAsync();
        DataSource = NpgsqlDataSource.Create(ConnectionString);
        await ExecuteAsync(CatalogSchema.CreateTablesSql);
    }

    public async Task DisposeAsync()
    {
        await DataSource.DisposeAsync();
        await _container.DisposeAsync();
    }

    public Task ResetAsync() => ExecuteAsync("truncate seats, sectors, events");

    public async Task InsertEventAsync(string name, DateTimeOffset startsAt, Guid? id = null)
    {
        await using var command = DataSource.CreateCommand(
            "insert into events (id, name, venue, starts_at) values (@id, @name, 'Main Arena', @startsAt)");
        command.Parameters.AddWithValue("id", id ?? Guid.NewGuid());
        command.Parameters.AddWithValue("name", name);
        command.Parameters.AddWithValue("startsAt", startsAt);
        await command.ExecuteNonQueryAsync();
    }

    private async Task ExecuteAsync(string sql)
    {
        await using var command = DataSource.CreateCommand(sql);
        await command.ExecuteNonQueryAsync();
    }
}