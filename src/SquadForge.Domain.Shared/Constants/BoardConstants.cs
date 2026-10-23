namespace SquadForge.Constants;

public static class BoardConstants
{
    public const int TitleMaxLength = 128;
    public const int DescriptionMaxLength = 1000;
    public const int LocationMaxLength = 128;
    public const int MinPlayersNeeded = 1;
    public const int MaxPlayersNeeded = 20;

    /// <summary>A listing without a game time stays on the board this long.</summary>
    public const int DefaultValidityDays = 14;

    public const int MaxDaysAhead = 60;
    public const int MaxOpenPerTeam = 5;

    public const int MessageMaxLength = 500;
    public const int ContactPhoneMaxLength = 32;

    /// <summary>Digits with the usual separators, e.g. "0532 123 45 67" or "+90 (532) 123-4567".</summary>
    public const string ContactPhonePattern = @"^\+?[0-9 ()\-]{7,32}$";
    public const int MinAge = 12;
    public const int MaxAge = 80;
}
