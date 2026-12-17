namespace Catalogo.Domain;

public sealed record Sector(Guid Id, Guid EventId, string Name, int PriceInCents);
