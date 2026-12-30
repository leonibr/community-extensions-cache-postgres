using Community.Microsoft.Extensions.Caching.PostgreSql;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Internal;
using Testcontainers.PostgreSql;
using Xunit;

namespace CachingTest;

public sealed class CacheReleaseTests : IClassFixture<CacheReleaseTests.Database>
{
    public sealed class Database : IAsyncLifetime
    {
        public PostgreSqlContainer Container { get; } = new PostgreSqlBuilder("postgres:latest").Build();
        public Task InitializeAsync() => Container.StartAsync();
        public Task DisposeAsync() => Container.DisposeAsync().AsTask();
    }

    private sealed class Clock : ISystemClock
    {
        public DateTimeOffset UtcNow { get; set; } = DateTimeOffset.UnixEpoch.AddDays(20000);
    }

    private readonly Database _database;
    private readonly Clock _clock = new();
    private readonly string _schema = $"cache_{Guid.NewGuid():N}";
    private static readonly TimeSpan Minute = TimeSpan.FromMinutes(1);

    public CacheReleaseTests(Database database) => _database = database;

    private ServiceProvider Build(string table = "items", bool refresh = true) =>
        new ServiceCollection().AddLogging().AddDistributedPostgreSqlCache(options =>
        {
            options.ConnectionString = _database.Container.GetConnectionString();
            options.SchemaName = _schema;
            options.TableName = table;
            options.CreateInfrastructure = true;
            options.SystemClock = _clock;
            options.DisableRemoveExpired = true;
            options.UpdateOnGetCacheItem = refresh;
        }).BuildServiceProvider();

    [Fact]
    public async Task GetAsync_WithoutRefresh_RespectsEarlierAbsoluteExpiration()
    {
        using var services = Build(refresh: false);
        var cache = services.GetRequiredService<IDistributedCache>();
        await cache.SetStringAsync("key", "value", new DistributedCacheEntryOptions
        {
            SlidingExpiration = Minute * 10,
            AbsoluteExpirationRelativeToNow = Minute
        });
        _clock.UtcNow += Minute * 2;
        Assert.Null(await cache.GetStringAsync("key"));
    }

    [Fact]
    public void Get_AtSlidingDeadline_DoesNotReviveEntry()
    {
        using var services = Build();
        var cache = services.GetRequiredService<IDistributedCache>();
        cache.SetString("key", "value", new DistributedCacheEntryOptions { SlidingExpiration = Minute });
        _clock.UtcNow += Minute;
        Assert.Null(cache.GetString("key"));
    }

    [Fact]
    public void Set_WithNonUtcAbsoluteExpiration_PreservesInstant()
    {
        using var services = Build();
        var cache = services.GetRequiredService<IDistributedCache>();
        cache.SetString("key", "value", new DistributedCacheEntryOptions
        {
            AbsoluteExpiration = (_clock.UtcNow + Minute).ToOffset(TimeSpan.FromHours(-3))
        });
        Assert.Equal("value", cache.GetString("key"));
        _clock.UtcNow += Minute * 2;
        Assert.Null(cache.GetString("key"));
    }

    [Fact]
    public void CreateInfrastructure_AllowsTwoTablesInSameSchema()
    {
        using var first = Build("first");
        using var second = Build("second");
        var a = first.GetRequiredService<IDistributedCache>();
        var b = second.GetRequiredService<IDistributedCache>();
        a.SetString("key", "one");
        b.SetString("key", "two");
        Assert.Equal("one", a.GetString("key"));
        Assert.Equal("two", b.GetString("key"));
    }
}
