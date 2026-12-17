using Catalogo.Api.Persistence;

using Microsoft.Extensions.Time.Testing;

namespace Catalogo.Tests;

[Collection(PostgresCollection.Name)]
public class EventReaderTests(PostgresFixture postgres) : IAsyncLifetime
{
    private const int AnyLimit = 100;

    private readonly DateTimeOffset _now = new(2026, 12, 17, 12, 0, 0, TimeSpan.Zero);

    public Task InitializeAsync() => postgres.ResetAsync();

    public Task DisposeAsync() => Task.CompletedTask;

    [Fact]
    public async Task Lists_only_events_that_have_not_started_ordered_by_date()
    {
        await postgres.InsertEventAsync("Past show", _now.AddDays(-1));
        await postgres.InsertEventAsync("Later show", _now.AddDays(30));
        await postgres.InsertEventAsync("Sooner show", _now.AddDays(5));

        var page = await CreateEventReader().ListUpcomingAsync(AnyLimit, null, CancellationToken.None);

        Assert.Equal(["Sooner show", "Later show"], page.Events.Select(e => e.Name));
    }

    [Fact]
    public async Task Returns_name_date_and_venue_of_each_event()
    {
        var startsAt = _now.AddDays(10);
        await postgres.InsertEventAsync("Rock Night", startsAt);

        var page = await CreateEventReader().ListUpcomingAsync(AnyLimit, null, CancellationToken.None);

        var upcomingEvent = Assert.Single(page.Events);
        Assert.Equal("Rock Night", upcomingEvent.Name);
        Assert.Equal("Main Arena", upcomingEvent.Venue);
        Assert.Equal(startsAt, upcomingEvent.StartsAt);
    }

    [Fact]
    public async Task Orders_events_with_the_same_start_by_id()
    {
        var startsAt = _now.AddDays(3);
        await postgres.InsertEventAsync("Third", startsAt, Guid.Parse("00000000-0000-0000-0000-000000000003"));
        await postgres.InsertEventAsync("First", startsAt, Guid.Parse("00000000-0000-0000-0000-000000000001"));
        await postgres.InsertEventAsync("Second", startsAt, Guid.Parse("00000000-0000-0000-0000-000000000002"));

        var page = await CreateEventReader().ListUpcomingAsync(AnyLimit, null, CancellationToken.None);

        Assert.Equal(["First", "Second", "Third"], page.Events.Select(e => e.Name));
    }

    [Fact]
    public async Task Returns_at_most_the_limit_and_a_cursor_when_there_are_more_events()
    {
        for (var day = 1; day <= 5; day++)
            await postgres.InsertEventAsync($"Show {day}", _now.AddDays(day));

        var page = await CreateEventReader().ListUpcomingAsync(2, null, CancellationToken.None);

        Assert.Equal(["Show 1", "Show 2"], page.Events.Select(e => e.Name));
        Assert.NotNull(page.NextCursor);
    }

    [Fact]
    public async Task Has_no_cursor_when_the_page_holds_all_remaining_events()
    {
        await postgres.InsertEventAsync("Show 1", _now.AddDays(1));
        await postgres.InsertEventAsync("Show 2", _now.AddDays(2));

        var page = await CreateEventReader().ListUpcomingAsync(2, null, CancellationToken.None);

        Assert.Equal(2, page.Events.Count);
        Assert.Null(page.NextCursor);
    }

    [Fact]
    public async Task Following_the_cursor_visits_every_event_once_even_when_starts_are_tied()
    {
        var tiedStart = _now.AddDays(2);
        await postgres.InsertEventAsync("Show 1", _now.AddDays(1));
        for (var index = 1; index <= 3; index++)
            await postgres.InsertEventAsync($"Tied {index}", tiedStart, Guid.Parse($"00000000-0000-0000-0000-00000000000{index}"));
        await postgres.InsertEventAsync("Show 3", _now.AddDays(3));
        var eventReader = CreateEventReader();

        var visitedNames = new List<string>();
        EventCursor? cursor = null;
        do
        {
            var page = await eventReader.ListUpcomingAsync(2, cursor, CancellationToken.None);
            visitedNames.AddRange(page.Events.Select(e => e.Name));
            cursor = page.NextCursor;
        }
        while (cursor is not null);

        Assert.Equal(["Show 1", "Tied 1", "Tied 2", "Tied 3", "Show 3"], visitedNames);
    }

    private EventReader CreateEventReader() => new(postgres.DataSource, new FakeTimeProvider(_now));
}