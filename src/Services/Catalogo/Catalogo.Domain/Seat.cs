namespace Catalogo.Domain;

public sealed record Seat(Guid Id, Guid SectorId, string Row, int Number);
