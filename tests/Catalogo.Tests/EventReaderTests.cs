using Catalogo.Api.Persistence;

using Microsoft.Extensions.Time.Testing;

using Npgsql;

using Testcontainers.PostgreSql;

namespace Catalogo.Tests;

public class EventReaderTests : IAsyncLifetime
{
    private readonly PostgreSqlContainer _container = new PostgreSqlBuilder("postgres:17-alpine").Build();
    private readonly DateTimeOffset _now = new(2026, 12, 17, 12, 0, 0, TimeSpan.Zero);

    public Task InitializeAsync() => _container.StartAsync();

    public Task DisposeAsync() => _container.DisposeAsync().AsTask();

    [Fact]
    public async Task Lists_only_events_that_have_not_started_ordered_by_date()
    {
        await using var dataSource = await CreateDataSourceWithSchemaAsync();
        await InsertEventAsync(dataSource, "Past show", _now.AddDays(-1));
        await InsertEventAsync(dataSource, "Later show", _now.AddDays(30));
        await InsertEventAsync(dataSource, "Sooner show", _now.AddDays(5));
        var eventReader = new EventReader(dataSource, new FakeTimeProvider(_now));

        var upcomingEvents = await eventReader.ListUpcomingAsync(CancellationToken.None);

        Assert.Equal(["Sooner show", "Later show"], upcomingEvents.Select(e => e.Name));
    }

    [Fact]
    public async Task Returns_name_date_and_venue_of_each_event()
    {
        await using var dataSource = await CreateDataSourceWithSchemaAsync();
        var startsAt = _now.AddDays(10);
        await InsertEventAsync(dataSource, "Rock Night", startsAt);
        var eventReader = new EventReader(dataSource, new FakeTimeProvider(_now));

        var upcomingEvent = Assert.Single(await eventReader.ListUpcomingAsync(CancellationToken.None));

        Assert.Equal("Rock Night", upcomingEvent.Name);
        Assert.Equal("Main Arena", upcomingEvent.Venue);
        Assert.Equal(startsAt, upcomingEvent.StartsAt);
    }

    private async Task<NpgsqlDataSource> CreateDataSourceWithSchemaAsync()
    {
        var dataSource = NpgsqlDataSource.Create(_container.GetConnectionString());
        await using var command = dataSource.CreateCommand(CatalogSchema.CreateTablesSql);
        await command.ExecuteNonQueryAsync();
        return dataSource;
    }

    private static async Task InsertEventAsync(NpgsqlDataSource dataSource, string name, DateTimeOffset startsAt)
    {
        await using var command = dataSource.CreateCommand(
            "insert into events (id, name, venue, starts_at) values (@id, @name, 'Main Arena', @startsAt)");
        command.Parameters.AddWithValue("id", Guid.NewGuid());
        command.Parameters.AddWithValue("name", name);
        command.Parameters.AddWithValue("startsAt", startsAt);
        await command.ExecuteNonQueryAsync();
    }
}