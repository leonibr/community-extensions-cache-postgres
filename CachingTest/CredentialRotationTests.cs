using Community.Microsoft.Extensions.Caching.PostgreSql;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;
using Testcontainers.PostgreSql;

namespace CachingTest;

public class CredentialRotationTests
{
    [Fact]
    public async Task DataSourceFactory_UsesRefreshedPasswordWithoutRebuildingCache()
    {
        await using var database = new PostgreSqlBuilder("postgres:latest").Build();
        await database.StartAsync();

        // Force every operation to authenticate, even after a successful write.
        var settings = new NpgsqlConnectionStringBuilder(database.GetConnectionString()) { Pooling = false };
        string password = settings.Password!;
        await using var admin = new NpgsqlConnection(settings.ConnectionString);
        await admin.OpenAsync();
        settings.Remove("Password");

        const string rotated = "rotated-test-password";
        var refreshed = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
        var builder = new NpgsqlDataSourceBuilder(settings.ConnectionString);
        int refreshCount = 0;
        builder.UsePeriodicPasswordProvider((_, _) =>
        {
            string current = Volatile.Read(ref password);
            // Seeing it twice means Npgsql already installed the first refresh.
            if (current == rotated && Interlocked.Increment(ref refreshCount) == 2)
                refreshed.TrySetResult(true);
            return ValueTask.FromResult(current);
        }, TimeSpan.FromMilliseconds(100), TimeSpan.FromMilliseconds(100));

        await using var services = new ServiceCollection()
            .AddLogging()
            .AddSingleton(_ => builder.Build())
            .AddDistributedPostgreSqlCache((sp, options) =>
            {
                var source = sp.GetRequiredService<NpgsqlDataSource>();
                options.DataSourceFactory = () => source;
                options.SchemaName = "cache";
                options.TableName = "items";
                options.DisableRemoveExpired = true;
            }).BuildServiceProvider();

        var cache = services.GetRequiredService<IDistributedCache>();
        await cache.SetStringAsync("key", "before");
        await using var change = new NpgsqlCommand("ALTER ROLE CURRENT_USER PASSWORD 'rotated-test-password'", admin);
        await change.ExecuteNonQueryAsync();

        var rejected = await Assert.ThrowsAsync<PostgresException>(() => cache.GetStringAsync("key"));
        Assert.Equal(PostgresErrorCodes.InvalidPassword, rejected.SqlState);

        Volatile.Write(ref password, rotated);
        await refreshed.Task.WaitAsync(TimeSpan.FromSeconds(15));
        Assert.Equal("before", await cache.GetStringAsync("key"));
        cache.SetString("key", "after");
        Assert.Equal("after", cache.GetString("key"));
    }
}
