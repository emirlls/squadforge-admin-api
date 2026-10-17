using SquadForge.Enums;

namespace SquadForge.Extensions;

public static class MatchFormatExtensions
{
    public static int GetPlayersOnPitch(this MatchFormat format) => (int)format;

    public static int GetOutfieldPlayerCount(this MatchFormat format) => (int)format - 1;
}
