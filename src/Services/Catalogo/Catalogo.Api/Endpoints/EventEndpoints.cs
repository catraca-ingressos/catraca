using Catalogo.Api.Persistence;
using Catalogo.Domain;

namespace Catalogo.Api.Endpoints;

public static class EventEndpoints
{
    public static IEndpointRouteBuilder MapEventEndpoints(this IEndpointRouteBuilder routes)
    {
        routes.MapGet("/events", ListUpcomingEvents)
            .WithName("ListUpcomingEvents")
            .WithSummary("Lists upcoming events")
            .WithDescription("Returns the events that have not started yet, ordered by start date, with name, date and venue.")
            .Produces<IReadOnlyList<Event>>();

        return routes;
    }

    private static async Task<IResult> ListUpcomingEvents(EventReader eventReader, CancellationToken cancellationToken) =>
        Results.Ok(await eventReader.ListUpcomingAsync(cancellationToken));
}