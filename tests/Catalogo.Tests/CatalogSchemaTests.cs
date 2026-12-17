namespace Catalogo.Tests;

[Collection(PostgresCollection.Name)]
public class CatalogSchemaTests(PostgresFixture postgres)
{
    [Fact]
    public async Task Events_are_indexed_by_start_date_and_id()
    {
        await using var command = postgres.DataSource.CreateCommand(
            "select indexdef from pg_indexes where indexname = 'ix_events_starts_at'");

        var indexDefinition = (string?)await command.ExecuteScalarAsync();

        Assert.NotNull(indexDefinition);
        Assert.Contains("(starts_at, id)", indexDefinition);
    }
}