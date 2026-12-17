using Catalogo.Api.Persistence;

using Microsoft.Extensions.Time.Testing;

namespace Catalogo.Tests;

[Collection(PostgresCollection.Name)]
public class EventReaderTests(PostgresFixture postgres) : IAsyncLifetime
{
    private readonly DateTimeOffset _now = new(2026, 12, 17, 12, 0, 0, TimeSpan.Zero);

    public Task InitializeAsync() => postgres.ResetAsync();

    public Task DisposeAsync() => Task.CompletedTask;

    [Fact]
    public async Task Lists_only_events_that_have_not_started_ordered_by_date()
    {
        await postgres.InsertEventAsync("Past show", _now.AddDays(-1));
        await postgres.InsertEventAsync("Later show", _now.AddDays(30));
        await postgres.InsertEventAsync("Sooner show", _now.AddDays(5));

        var upcomingEvents = await CreateEventReader().ListUpcomingAsync(CancellationToken.None);

        Assert.Equal(["Sooner show", "Later show"], upcomingEvents.Select(e => e.Name));
    }

    [Fact]
    public async Task Returns_name_date_and_venue_of_each_event()
    {
        var startsAt = _now.AddDays(10);
        await postgres.InsertEventAsync("Rock Night", startsAt);

        var upcomingEvent = Assert.Single(await CreateEventReader().ListUpcomingAsync(CancellationToken.None));

        Assert.Equal("Rock Night", upcomingEvent.Name);
        Assert.Equal("Main Arena", upcomingEvent.Venue);
        Assert.Equal(startsAt, upcomingEvent.StartsAt);
    }

    private EventReader CreateEventReader() => new(postgres.DataSource, new FakeTimeProvider(_now));
}