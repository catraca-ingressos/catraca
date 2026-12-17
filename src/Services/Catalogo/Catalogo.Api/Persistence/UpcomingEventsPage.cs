using Catalogo.Domain;

namespace Catalogo.Api.Persistence;

public sealed record UpcomingEventsPage(IReadOnlyList<Event> Events, EventCursor? NextCursor);