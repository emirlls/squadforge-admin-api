using System;
using System.IO;
using Microsoft.Extensions.Options;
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
        return $"{_options.ApiBaseUrl.TrimEnd('/')}/{SquadForgeRemoteServiceConsts.RoutePrefix}/teams/{team.Id}/logo?v={version}";
    }

    private string BuildClientLink(string pathTemplate, string token)
    {
        var path = pathTemplate.Replace(SquadForgeLinkOptions.TokenPlaceholder, Uri.EscapeDataString(token));
        return $"{_options.ClientAppUrl.TrimEnd('/')}/{path.TrimStart('/')}";
    }
}
