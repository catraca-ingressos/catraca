namespace Catalogo.Domain;

public sealed record Event(Guid Id, string Name, string Venue, DateTimeOffset StartsAt);
