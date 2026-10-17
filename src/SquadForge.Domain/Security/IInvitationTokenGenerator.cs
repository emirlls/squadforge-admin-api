namespace SquadForge.Security;

/// <summary>Creates unguessable, URL-safe tokens for team and match invitation links.</summary>
public interface IInvitationTokenGenerator
{
    string Generate();
}
