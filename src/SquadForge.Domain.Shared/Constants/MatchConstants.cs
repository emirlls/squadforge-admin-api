namespace SquadForge.Constants;

public static class MatchConstants
{
    public const int InvitationTokenMaxLength = 64;
    public const int MinInvitationValidityHours = 1;
    public const int DefaultInvitationValidityHours = 72;
    public const int MaxInvitationValidityHours = 336;

    public const int VenueNameMaxLength = 128;
    public const int VenueAddressMaxLength = 256;
    public const int NotesMaxLength = 1000;
    public const int CancellationReasonMaxLength = 256;

    public const int MinDurationMinutes = 20;
    public const int MaxDurationMinutes = 180;
    public const int DefaultDurationMinutes = 60;

    public const int MaxScore = 99;

    /// <summary>Matches not yet completed or cancelled (awaiting an opponent, scheduled, result pending).</summary>
    public const int MaxActivePerTeam = 20;
}
