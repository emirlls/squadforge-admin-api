using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using SquadForge.Dtos.TeamInvitations;
using SquadForge.Dtos.Teams;
using Volo.Abp.Application.Services;

namespace SquadForge.Services.TeamInvitations;

public interface ITeamInvitationAppService : IApplicationService
{
    Task<TeamInvitationDto> CreateAsync(
        Guid teamId,
        TeamInvitationCreateDto input,
        CancellationToken cancellationToken = default
    );

    Task<List<TeamInvitationDto>> GetListAsync(Guid teamId, CancellationToken cancellationToken = default);

    Task RevokeAsync(Guid teamId, Guid invitationId, CancellationToken cancellationToken = default);

    Task<TeamInvitationPreviewDto> GetPreviewAsync(string token, CancellationToken cancellationToken = default);

    Task<TeamDto> AcceptAsync(
        string token,
        TeamInvitationAcceptDto input,
        CancellationToken cancellationToken = default
    );
}
