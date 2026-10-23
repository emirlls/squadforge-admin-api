using System.Threading;
using System.Threading.Tasks;
using SquadForge.Dtos.Board;
using Volo.Abp.Application.Services;

namespace SquadForge.Services.Board;

public interface IBoardPreferenceAppService : IApplicationService
{
    Task<BoardPreferencesDto> GetAsync(CancellationToken cancellationToken = default);

    Task<BoardPreferencesDto> UpdateAsync(BoardPreferencesDto input, CancellationToken cancellationToken = default);
}
