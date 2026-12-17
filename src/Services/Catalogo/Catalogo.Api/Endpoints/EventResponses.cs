using Catalogo.Domain;

namespace Catalogo.Api.Endpoints;

public sealed record EventResponse(Guid Id, string Name, string Venue, DateTimeOffset StartsAt)
{
    public static EventResponse From(Event catalogEvent) =>
        new(catalogEvent.Id, catalogEvent.Name, catalogEvent.Venue, catalogEvent.StartsAt);
}

public sealed record EventPageResponse(IReadOnlyList<EventResponse> Items, string? NextCursor);