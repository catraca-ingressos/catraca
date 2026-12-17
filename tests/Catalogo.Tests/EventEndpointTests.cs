using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;

namespace Catalogo.Tests;

[Collection(PostgresCollection.Name)]
public class EventEndpointTests(PostgresFixture postgres) : IAsyncLifetime, IDisposable
{
    private readonly WebApplicationFactory<Program> _factory = new WebApplicationFactory<Program>()
        .WithWebHostBuilder(builder =>
        {
            builder.UseEnvironment("Testing");
            builder.UseSetting("ConnectionStrings:Postgres", postgres.ConnectionString);
        });

    public Task InitializeAsync() => postgres.ResetAsync();

    public Task DisposeAsync() => Task.CompletedTask;

    public void Dispose() => _factory.Dispose();

    [Fact]
    public async Task Responds_with_the_upcoming_events_in_the_documented_format()
    {
        var startsAt = DateTimeOffset.FromUnixTimeSeconds(DateTimeOffset.UtcNow.AddDays(10).ToUnixTimeSeconds());
        await postgres.InsertEventAsync("Past show", DateTimeOffset.UtcNow.AddDays(-1));
        await postgres.InsertEventAsync("Rock Night", startsAt);

        var response = await _factory.CreateClient().GetAsync("/events");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        var item = Assert.Single(body.GetProperty("items").EnumerateArray());
        Assert.Equal("Rock Night", item.GetProperty("name").GetString());
        Assert.Equal("Main Arena", item.GetProperty("venue").GetString());
        Assert.True(item.TryGetProperty("id", out _));
        Assert.Equal(startsAt, item.GetProperty("startsAt").GetDateTimeOffset());
        Assert.Equal(JsonValueKind.Null, body.GetProperty("nextCursor").ValueKind);
    }

    [Fact]
    public async Task Following_nextCursor_returns_the_next_page()
    {
        for (var day = 1; day <= 3; day++)
            await postgres.InsertEventAsync($"Show {day}", DateTimeOffset.UtcNow.AddDays(day));
        var client = _factory.CreateClient();

        var firstPage = await client.GetFromJsonAsync<JsonElement>("/events?limit=2");
        var nextCursor = firstPage.GetProperty("nextCursor").GetString();
        var secondPage = await client.GetFromJsonAsync<JsonElement>($"/events?limit=2&cursor={nextCursor}");

        Assert.Equal(2, firstPage.GetProperty("items").GetArrayLength());
        Assert.NotNull(nextCursor);
        var lastItem = Assert.Single(secondPage.GetProperty("items").EnumerateArray());
        Assert.Equal("Show 3", lastItem.GetProperty("name").GetString());
        Assert.Equal(JsonValueKind.Null, secondPage.GetProperty("nextCursor").ValueKind);
    }

    [Fact]
    public async Task Caps_the_limit_at_the_maximum()
    {
        for (var day = 1; day <= 101; day++)
            await postgres.InsertEventAsync($"Show {day}", DateTimeOffset.UtcNow.AddDays(day));

        var body = await _factory.CreateClient().GetFromJsonAsync<JsonElement>("/events?limit=1000");

        Assert.Equal(100, body.GetProperty("items").GetArrayLength());
        Assert.NotEqual(JsonValueKind.Null, body.GetProperty("nextCursor").ValueKind);
    }

    [Theory]
    [InlineData("/events?limit=0")]
    [InlineData("/events?limit=-5")]
    [InlineData("/events?cursor=garbage")]
    public async Task Rejects_invalid_pagination_parameters(string url)
    {
        var response = await _factory.CreateClient().GetAsync(url);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
}