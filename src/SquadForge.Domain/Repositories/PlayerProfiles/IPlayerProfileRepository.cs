using System;
using System.Threading;
using System.Threading.Tasks;
using SquadForge.Entities.PlayerProfiles;
using Volo.Abp.Domain.Repositories;

namespace SquadForge.Repositories.PlayerProfiles;

public interface IPlayerProfileRepository : IRepository<PlayerProfile, Guid>
{
    Task<PlayerProfile?> FindByUserIdAsync(Guid userId, CancellationToken cancellationToken = default);
}
