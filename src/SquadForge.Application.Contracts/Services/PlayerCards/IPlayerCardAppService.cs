using System.Threading;
using System.Threading.Tasks;
using SquadForge.Dtos.PlayerCards;
using Volo.Abp.Application.Services;

namespace SquadForge.Services.PlayerCards;

public interface IPlayerCardAppService : IApplicationService
{
    Task<PlayerCardDto> GetMineAsync(CancellationToken cancellationToken = default);
}
