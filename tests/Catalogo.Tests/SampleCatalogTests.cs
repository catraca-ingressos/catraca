using Catalogo.Application.SampleData;

namespace Catalogo.Tests;

public class SampleCatalogTests
{
    private readonly SampleCatalog _catalog = SampleCatalog.Create();

    [Fact]
    public void Creates_one_event_with_two_sectors_and_one_thousand_seats()
    {
        Assert.Equal(2, _catalog.Sectors.Count);
        Assert.Equal(1_000, _catalog.Seats.Count);
        Assert.All(_catalog.Sectors, sector => Assert.Equal(_catalog.Event.Id, sector.EventId));
    }

    [Fact]
    public void Every_seat_belongs_to_a_sector_and_has_a_unique_id_and_position()
    {
        var sectorIds = _catalog.Sectors.Select(sector => sector.Id).ToHashSet();

        Assert.All(_catalog.Seats, seat => Assert.Contains(seat.SectorId, sectorIds));
        Assert.Equal(1_000, _catalog.Seats.Select(seat => seat.Id).Distinct().Count());
        Assert.Equal(1_000, _catalog.Seats.Select(seat => (seat.SectorId, seat.Row, seat.Number)).Distinct().Count());
    }

    [Fact]
    public void Creates_the_same_ids_on_every_call()
    {
        var again = SampleCatalog.Create();

        Assert.Equal(_catalog.Event.Id, again.Event.Id);
        Assert.Equal(_catalog.Seats.Select(seat => seat.Id), again.Seats.Select(seat => seat.Id));
    }
}
