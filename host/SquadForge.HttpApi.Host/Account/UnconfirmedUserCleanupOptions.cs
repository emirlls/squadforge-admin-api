namespace SquadForge.Account;

/// <summary>Removal of sign-ups that are never confirmed (SquadForge:UnconfirmedUsers section).</summary>
public class UnconfirmedUserCleanupOptions
{
    /// <summary>Days a new account has to confirm its address before it is removed.</summary>
    public int RetentionDays { get; set; } = 7;

    public int IntervalMinutes { get; set; } = 360;

    /// <summary>Accounts looked at per run; the rest wait for the next one.</summary>
    public int BatchSize { get; set; } = 100;
}
