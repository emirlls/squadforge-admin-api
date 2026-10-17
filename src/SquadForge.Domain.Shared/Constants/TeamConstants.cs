namespace SquadForge.Constants;

public static class TeamConstants
{
    public const int NameMinLength = 2;
    public const int NameMaxLength = 64;
    public const int ShortNameMaxLength = 5;
    public const int DescriptionMaxLength = 512;
    public const int HomeGroundMaxLength = 128;
    public const int ColorMaxLength = 7;
    public const string ColorPattern = "^#[0-9A-Fa-f]{6}$";
    public const int LogoBlobNameMaxLength = 256;

    public const int DisplayNameMaxLength = 64;
    public const int MinShirtNumber = 1;
    public const int MaxShirtNumber = 99;

    public const int DefaultMaxSquadSize = 30;
    public const int DefaultMaxCoachedTeamsPerUser = 5;
}
