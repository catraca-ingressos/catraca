using StackExchange.Redis;

using Testcontainers.Redis;

namespace IntegrationTests;

public class RedisTests : IAsyncLifetime
{
    private readonly RedisContainer _container = new RedisBuilder("redis:7-alpine").Build();

    public Task InitializeAsync() => _container.StartAsync();

    public Task DisposeAsync() => _container.DisposeAsync().AsTask();

    [Fact]
    public async Task Grava_e_le_uma_chave()
    {
        await using var redis = await ConnectionMultiplexer.ConnectAsync(_container.GetConnectionString());
        var db = redis.GetDatabase();

        await db.StringSetAsync("chave", "valor");
        var value = await db.StringGetAsync("chave");

        Assert.Equal("valor", value.ToString());
    }
}