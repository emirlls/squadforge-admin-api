using System;
using System.IO;
using Microsoft.Extensions.Options;
using SquadForge.Entities.ProfilePhotos;
using SquadForge.Entities.Teams;
using Volo.Abp.DependencyInjection;

namespace SquadForge.Links;

public class SquadForgeLinkGenerator : ISquadForgeLinkGenerator, ITransientDependency
{
    private readonly SquadForgeLinkOptions _options;

    public SquadForgeLinkGenerator(IOptions<SquadForgeLinkOptions> options)
    {
        _options = options.Value;
    }

    public string GetTeamInvitationLink(string token) => BuildClientLink(_options.TeamInvitationPath, token);

    public string GetMatchInvitationLink(string token) => BuildClientLink(_options.MatchInvitationPath, token);

    public string? GetTeamLogoUrl(Team team)
    {
        if (team.LogoBlobName is null)
        {
            return null;
        }

        var version = Path.GetFileNameWithoutExtension(team.LogoBlobName);
        return $"{GetApiUrl()}/teams/{team.Id}/logo?v={version}";
    }

    public string GetProfilePhotoUrl(ProfilePhoto photo)
    {
        var version = Path.GetFileNameWithoutExtension(photo.BlobName);
        return $"{GetApiUrl()}/users/{photo.UserId}/photo?v={version}";
    }

    private string GetApiUrl() => $"{_options.ApiBaseUrl.TrimEnd('/')}/{SquadForgeRemoteServiceConsts.RoutePrefix}";

    private string BuildClientLink(string pathTemplate, string token)
    {
        var path = pathTemplate.Replace(SquadForgeLinkOptions.TokenPlaceholder, Uri.EscapeDataString(token));
        return $"{_options.ClientAppUrl.TrimEnd('/')}/{path.TrimStart('/')}";
    }
}
