using Catalogo.Domain;

using Npgsql;

namespace Catalogo.Api.Persistence;

public sealed class EventReader(NpgsqlDataSource dataSource, TimeProvider timeProvider)
{
    public async Task<IReadOnlyList<Event>> ListUpcomingAsync(CancellationToken cancellationToken)
    {
        await using var command = dataSource.CreateCommand(
            "select id, name, venue, starts_at from events where starts_at > @now order by starts_at");
        command.Parameters.AddWithValue("now", timeProvider.GetUtcNow());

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

        return upcomingEvents;
    }
}