namespace SquadForge;

public static class AuthConstants
{
    /// <summary>OAuth scope and token audience of this API.</summary>
    public const string Scope = "SquadForge";
    public const string Audience = "SquadForge";

    public const string AppClientIdKey = "AuthServer:AppClientId";
    public const string SwaggerClientIdKey = "AuthServer:SwaggerClientId";
    public const string DefaultAppClientId = "SquadForge_App";
    public const string DefaultSwaggerClientId = "SquadForge_Swagger";

    /// <summary>Default role every self-registered user gets; holds the player permissions.</summary>
    public const string PlayerRoleName = "player";
}
