using Catalogo.Domain;

using Npgsql;

using NpgsqlTypes;

namespace Catalogo.Api.Persistence;

public sealed class EventReader(NpgsqlDataSource dataSource, TimeProvider timeProvider)
{
    public async Task<UpcomingEventsPage> ListUpcomingAsync(int limit, EventCursor? after, CancellationToken cancellationToken)
    {
        // Reads one extra row to know whether there is a next page.
        await using var command = dataSource.CreateCommand("""
            select id, name, venue, starts_at
            from events
            where starts_at > @now
              and (@afterStartsAt is null or (starts_at, id) > (@afterStartsAt, @afterEventId))
            order by starts_at, id
            limit @pageSize
            """);
        command.Parameters.AddWithValue("now", timeProvider.GetUtcNow());
        command.Parameters.AddWithValue("afterStartsAt", NpgsqlDbType.TimestampTz, (object?)after?.StartsAt ?? DBNull.Value);
        command.Parameters.AddWithValue("afterEventId", NpgsqlDbType.Uuid, (object?)after?.EventId ?? DBNull.Value);
        command.Parameters.AddWithValue("pageSize", limit + 1);

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);

        var upcomingEvents = new List<Event>();
        while (await reader.ReadAsync(cancellationToken))
        {
            upcomingEvents.Add(new Event(
                reader.GetGuid(0),
                reader.GetString(1),
                reader.GetString(2),
                reader.GetFieldValue<DateTimeOffset>(3)));
        }

        if (upcomingEvents.Count <= limit)
            return new UpcomingEventsPage(upcomingEvents, null);

        var pageEvents = upcomingEvents.Take(limit).ToList();
        var lastEvent = pageEvents[^1];
        return new UpcomingEventsPage(pageEvents, new EventCursor(lastEvent.StartsAt, lastEvent.Id));
    }
}