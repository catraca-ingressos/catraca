using Catalogo.Application.SampleData;

using Npgsql;

namespace Catalogo.Api.Persistence;

public sealed class CatalogSeeder(NpgsqlDataSource dataSource, ILogger<CatalogSeeder> logger)
{
    public async Task SeedAsync(CancellationToken cancellationToken)
    {
        var catalog = SampleCatalog.Create();

        await using var connection = await dataSource.OpenConnectionAsync(cancellationToken);
        await using var transaction = await connection.BeginTransactionAsync(cancellationToken);

        await ExecuteAsync(connection, transaction, CatalogSchema.CreateTablesSql, cancellationToken);

        await ExecuteAsync(connection, transaction,
            "insert into events (id, name, venue, starts_at) values (@id, @name, @venue, @startsAt) on conflict (id) do nothing",
            cancellationToken,
            ("id", catalog.Event.Id), ("name", catalog.Event.Name), ("venue", catalog.Event.Venue), ("startsAt", catalog.Event.StartsAt));

        foreach (var sector in catalog.Sectors)
            await ExecuteAsync(connection, transaction,
                "insert into sectors (id, event_id, name, price_in_cents) values (@id, @eventId, @name, @price) on conflict (id) do nothing",
                cancellationToken,
                ("id", sector.Id), ("eventId", sector.EventId), ("name", sector.Name), ("price", sector.PriceInCents));

        foreach (var seat in catalog.Seats)
            await ExecuteAsync(connection, transaction,
                "insert into seats (id, sector_id, row, number) values (@id, @sectorId, @row, @number) on conflict (id) do nothing",
                cancellationToken,
                ("id", seat.Id), ("sectorId", seat.SectorId), ("row", seat.Row), ("number", seat.Number));

        await transaction.CommitAsync(cancellationToken);
        logger.LogInformation("Seed do catalogo aplicado: {SectorCount} setores, {SeatCount} assentos",
            catalog.Sectors.Count, catalog.Seats.Count);
    }

    private static async Task ExecuteAsync(
        NpgsqlConnection connection,
        NpgsqlTransaction transaction,
        string sql,
        CancellationToken cancellationToken,
        params (string Name, object Value)[] parameters)
    {
        await using var command = new NpgsqlCommand(sql, connection, transaction);
        foreach (var (name, value) in parameters)
            command.Parameters.AddWithValue(name, value);
        await command.ExecuteNonQueryAsync(cancellationToken);
    }
}