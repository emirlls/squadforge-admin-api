using SquadForge.Constants;

namespace SquadForge;

public static class SquadForgeDbProperties
{
    public static string DbTablePrefix { get; set; } = string.Empty;

    public static string? DbSchema { get; set; } = DatabaseConstants.SchemaName;

    public const string ConnectionStringName = "SquadForge";
}
