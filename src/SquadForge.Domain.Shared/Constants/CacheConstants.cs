namespace SquadForge.Constants;

public static class CacheConstants
{
    public const string RedisConfigurationKey = "Redis:Configuration";

    public static class TeamStatistics
    {
        public const string CacheName = "SquadForge.TeamStatistics";
        public const int AbsoluteExpirationMinutes = 30;
    }
}
