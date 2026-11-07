using System;
using System.Globalization;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Options;
using SquadForge.Dtos.TeamInvitations;
using SquadForge.Links;
using SquadForge.Localization;
using SquadForge.Services.TeamInvitations;
using Volo.Abp;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Domain.Entities;

namespace SquadForge.LinkPreviews;

/// <summary>
/// The preview of a team invitation link: "Mavi Şimşekler is calling you up", who invites and the squad size, with the
/// team logo. A link that no longer works shows the general SquadForge preview, revealing nothing about the team.
/// </summary>
public class TeamInvitationLinkPreview : ITransientDependency
{
    /// <summary>The web client's share image, for links without a team logo.</summary>
    private const string SiteImagePath = "/og-image.jpg";

    private readonly ITeamInvitationAppService _invitationAppService;
    private readonly ISquadForgeLinkGenerator _linkGenerator;
    private readonly IStringLocalizer<SquadForgeResource> _localizer;
    private readonly SquadForgeLinkOptions _linkOptions;

    public TeamInvitationLinkPreview(
        ITeamInvitationAppService invitationAppService,
        ISquadForgeLinkGenerator linkGenerator,
        IStringLocalizer<SquadForgeResource> localizer,
        IOptions<SquadForgeLinkOptions> linkOptions)
    {
        _invitationAppService = invitationAppService;
        _linkGenerator = linkGenerator;
        _localizer = localizer;
        _linkOptions = linkOptions.Value;
    }

    public async Task<OpenGraphPage> BuildAsync(string token, CancellationToken cancellationToken = default)
    {
        var url = _linkGenerator.GetTeamInvitationLink(token);
        var invitation = await FindUsableAsync(token, cancellationToken);
        if (invitation is null)
        {
            return new OpenGraphPage(
                _localizer["LinkPreview:Default:Title"],
                _localizer["LinkPreview:Default:Description"],
                url,
                SiteImageUrl,
                IsWideImage: true,
                Language);
        }

        return new OpenGraphPage(
            _localizer["LinkPreview:TeamInvitation:Title", invitation.TeamName],
            _localizer["LinkPreview:TeamInvitation:Description", invitation.HeadCoachName, invitation.TeamName, invitation.MemberCount],
            url,
            invitation.LogoUrl ?? SiteImageUrl,
            IsWideImage: invitation.LogoUrl is null,
            Language);
    }

    private string SiteImageUrl => _linkOptions.ClientAppUrl.TrimEnd('/') + SiteImagePath;

    private static string Language => CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;

    /// <summary>The invitation behind the token, or null when it is unknown, expired, revoked or used up.</summary>
    private async Task<TeamInvitationPreviewDto?> FindUsableAsync(string token, CancellationToken cancellationToken)
    {
        try
        {
            var invitation = await _invitationAppService.GetPreviewAsync(token, cancellationToken);
            return invitation.IsUsable ? invitation : null;
        }
        catch (Exception exception) when (exception is BusinessException or EntityNotFoundException)
        {
            return null;
        }
    }
}
