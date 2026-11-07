using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Volo.Abp.AspNetCore.Mvc;
using Volo.Abp.Localization;

namespace SquadForge.LinkPreviews;

/// <summary>
/// Link previews for messaging apps. Their crawlers do not run the web client's scripts, so for them nginx sends the
/// web client's shareable links here (deploy/server/nginx/squadforge.conf) and they get Open Graph tags instead.
/// Anonymous; the page is cached briefly, as a crawler may fetch the same link for every chat it is posted in.
/// </summary>
[ApiExplorerSettings(IgnoreApi = true)]
[Route(RoutePrefix)]
public class LinkPreviewController : AbpControllerBase
{
    public const string RoutePrefix = "link-previews";

    /// <summary>The site's own language, for crawlers that ask for none.</summary>
    private const string DefaultLanguage = "tr";

    private const string CacheControl = "public, max-age=300";

    private readonly TeamInvitationLinkPreview _teamInvitationPreview;

    public LinkPreviewController(TeamInvitationLinkPreview teamInvitationPreview)
    {
        _teamInvitationPreview = teamInvitationPreview;
    }

    /// <summary>The preview of a team invitation link (<c>/join/team/{token}</c> in the web client).</summary>
    [HttpGet("team-invitations/{token}")]
    public async Task<ContentResult> GetTeamInvitationAsync(string token, CancellationToken cancellationToken = default)
    {
        OpenGraphPage page;
        using (UseDefaultLanguageWhenNoneAsked())
        {
            page = await _teamInvitationPreview.BuildAsync(token, cancellationToken);
        }

        Response.Headers.CacheControl = CacheControl;
        Response.Headers["X-Robots-Tag"] = "noindex, nofollow";
        return Content(OpenGraphPageRenderer.Render(page), "text/html; charset=utf-8");
    }

    /// <summary>Request localization already applied an Accept-Language header; without one the texts are Turkish.</summary>
    private IDisposable? UseDefaultLanguageWhenNoneAsked() =>
        Request.Headers.AcceptLanguage.Count == 0 ? CultureHelper.Use(DefaultLanguage) : null;
}
