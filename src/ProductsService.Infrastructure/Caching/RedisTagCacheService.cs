using Microsoft.Extensions.Logging;
using ProductsService.Application.Common.Interfaces;
using StackExchange.Redis;
using System.Text.Json;

namespace ProductsService.Infrastructure.Caching;

public sealed class RedisTagCacheService(
    IConnectionMultiplexer redis,
    ILogger<RedisTagCacheService> logger) : ITagCacheService
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    private const string TagMapKey = "products:tag-map";
    private static readonly TimeSpan Ttl = TimeSpan.FromDays(7);

    private IDatabase Db => redis.GetDatabase();

    public async Task<Dictionary<Guid, string>?> GetTagMapAsync(CancellationToken ct = default)
    {
        try
        {
            var value = await Db.StringGetAsync(TagMapKey);
            if (!value.HasValue) return null;
            return JsonSerializer.Deserialize<Dictionary<Guid, string>>((string)value!, JsonOptions);
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Redis read failed for key {Key}.", TagMapKey);
            return null;
        }
    }

    public async Task SetTagMapAsync(Dictionary<Guid, string> map, CancellationToken ct = default)
    {
        try
        {
            var sorted = map.OrderBy(kv => kv.Value)
                            .ToDictionary(kv => kv.Key, kv => kv.Value);
            var json = JsonSerializer.Serialize(sorted, JsonOptions);
            await Db.StringSetAsync(TagMapKey, json, Ttl);
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Redis write failed for key {Key}.", TagMapKey);
        }
    }

    public async Task InvalidateTagsAsync(CancellationToken ct = default)
    {
        try
        {
            await Db.KeyDeleteAsync(TagMapKey);
            logger.LogInformation("Tags cache invalidated.");
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Redis tags cache invalidation failed.");
        }
    }
}