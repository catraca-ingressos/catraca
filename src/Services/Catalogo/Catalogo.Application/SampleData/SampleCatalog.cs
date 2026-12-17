using System.Security.Cryptography;
using System.Text;
using Catalogo.Domain;

namespace Catalogo.Application.SampleData;

public sealed record SampleCatalog(Event Event, IReadOnlyList<Sector> Sectors, IReadOnlyList<Seat> Seats)
{
    private const int RowsPerSector = 20;
    private const int PremiumSeatsPerRow = 20;
    private const int StandardSeatsPerRow = 30;

    public static SampleCatalog Create()
    {
        var sampleEvent = new Event(
            StableId("event:sample-festival"),
            "Sample Festival",
            "Sample Arena",
            new DateTimeOffset(2027, 1, 15, 21, 0, 0, TimeSpan.Zero));

        var premium = new Sector(StableId("sector:premium"), sampleEvent.Id, "Premium", 30_000);
        var standard = new Sector(StableId("sector:standard"), sampleEvent.Id, "Standard", 12_000);

        var seats = CreateSeats(premium, PremiumSeatsPerRow)
            .Concat(CreateSeats(standard, StandardSeatsPerRow))
            .ToList();

        return new SampleCatalog(sampleEvent, [premium, standard], seats);
    }

    private static IEnumerable<Seat> CreateSeats(Sector sector, int seatsPerRow)
    {
        for (var rowIndex = 0; rowIndex < RowsPerSector; rowIndex++)
        {
            var row = ((char)('A' + rowIndex)).ToString();
            for (var number = 1; number <= seatsPerRow; number++)
                yield return new Seat(StableId($"seat:{sector.Name}:{row}:{number}"), sector.Id, row, number);
        }
    }

    // Ids derivados do nome: rodar o seed de novo gera os mesmos ids, e o banco ignora os repetidos.
    private static Guid StableId(string key) => new(MD5.HashData(Encoding.UTF8.GetBytes(key)));
}
