using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using SquadForge.Entities.TeamInvitations;
using Volo.Abp.Domain.Repositories;

namespace SquadForge.Repositories.TeamInvitations;

public interface ITeamInvitationRepository : IRepository<TeamInvitation, Guid>
{
    Task<TeamInvitation?> FindByTokenAsync(
        string token,
        CancellationToken cancellationToken = default
    );

    Task<List<TeamInvitation>> GetUsableListAsync(
        Guid teamId,
        DateTime now,
        CancellationToken cancellationToken = default
    );
}
