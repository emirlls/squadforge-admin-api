using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using StackExchange.Redis;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Timing;

namespace SquadForge.Emailing;

/// <summary>Limits for mails a visitor can trigger without signing in (SquadForge:Mail section).</summary>
public class MailSendLimitOptions
{
    /// <summary>Minimum time between two mails of the same kind to the same user.</summary>
    public int CooldownSeconds { get; set; } = 120;

    /// <summary>Mails of one kind a single user can receive per day.</summary>
    public int PerUserPerDay { get; set; } = 5;

    /// <summary>All such mails per day, kept below the mail provider's daily quota.</summary>
    public int PerDay { get; set; } = 90;
}

/// <summary>
/// nginx limits requests per IP address; this limits the mails themselves, so many addresses together can
/// neither flood one inbox nor use up the provider's quota. Counters live in Redis and are shared by all API
/// instances. A refused mail is skipped silently: the caller answers the same way, as for unknown addresses.
/// </summary>
public class MailSendLimiter : ITransientDependency
{
    private const string KeyPrefix = "SquadForge:mail";

    private readonly IConnectionMultiplexer _redis;
    private readonly IClock _clock;
    private readonly MailSendLimitOptions _options;
    private readonly ILogger<MailSendLimiter> _logger;

    public MailSendLimiter(
        IConnectionMultiplexer redis,
        IClock clock,
        IOptions<MailSendLimitOptions> options,
        ILogger<MailSendLimiter> logger)
    {
        _redis = redis;
        _clock = clock;
        _options = options.Value;
        _logger = logger;
    }

    public async Task<bool> TryAcquireAsync(string kind, Guid userId)
    {
        var database = _redis.GetDatabase();
        var day = _clock.Now.ToString("yyyyMMdd");

        var cooldownKey = $"{KeyPrefix}:{kind}:cooldown:{userId:N}";
        if (!await database.StringSetAsync(cooldownKey, 1, TimeSpan.FromSeconds(_options.CooldownSeconds), When.NotExists))
        {
            _logger.LogInformation("Skipped a {Kind} mail to user {UserId}: sent less than {Seconds} s ago.", kind, userId, _options.CooldownSeconds);
            return false;
        }

        if (await IncrementForTodayAsync(database, $"{KeyPrefix}:{kind}:user:{userId:N}:{day}") > _options.PerUserPerDay)
        {
            _logger.LogWarning("Skipped a {Kind} mail to user {UserId}: daily limit of {Limit} reached.", kind, userId, _options.PerUserPerDay);
            return false;
        }

        if (await IncrementForTodayAsync(database, $"{KeyPrefix}:all:{day}") > _options.PerDay)
        {
            _logger.LogWarning("Skipped a {Kind} mail: the daily limit of {Limit} mails for the whole site is reached.", kind, _options.PerDay);
            return false;
        }

        return true;
    }

    private static async Task<long> IncrementForTodayAsync(IDatabase database, string key)
    {
        var count = await database.StringIncrementAsync(key);
        if (count == 1)
        {
            await database.KeyExpireAsync(key, TimeSpan.FromDays(2));
        }

        return count;
    }
}
