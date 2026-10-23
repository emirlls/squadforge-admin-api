using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using SquadForge.Constants;
using SquadForge.Dtos.AttendancePolls;
using SquadForge.Entities.AttendancePolls;
using SquadForge.Entities.Teams;
using SquadForge.Etos.AttendancePolls;
using SquadForge.Managers.AttendancePolls;
using SquadForge.Models.AttendancePolls;
using SquadForge.Permissions.AttendancePolls;
using SquadForge.Profiles.AttendancePolls;
using SquadForge.Repositories.AttendancePolls;
using SquadForge.Repositories.Matches;
using SquadForge.Repositories.Teams;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.EventBus.Distributed;
using Volo.Abp.Users;

namespace SquadForge.Services.AttendancePolls;

[Authorize]
public class AttendancePollAppService : SquadForgeAppService, IAttendancePollAppService
{
    private readonly ITeamRepository _teamRepository;
    private readonly IMatchRepository _matchRepository;
    private readonly IAttendancePollRepository _pollRepository;
    private readonly IAttendanceResponseRepository _responseRepository;
    private readonly AttendancePollManager _pollManager;
    private readonly AttendancePollMapper _pollMapper;
    private readonly IDistributedEventBus _distributedEventBus;

    public AttendancePollAppService(
        ITeamRepository teamRepository,
        IMatchRepository matchRepository,
        IAttendancePollRepository pollRepository,
        IAttendanceResponseRepository responseRepository,
        AttendancePollManager pollManager,
        AttendancePollMapper pollMapper,
        IDistributedEventBus distributedEventBus
    )
    {
        _teamRepository = teamRepository;
        _matchRepository = matchRepository;
        _pollRepository = pollRepository;
        _responseRepository = responseRepository;
        _pollManager = pollManager;
        _pollMapper = pollMapper;
        _distributedEventBus = distributedEventBus;
    }

    [Authorize(AttendancePollPermissions.Create)]
    public async Task<AttendancePollDto> CreateAsync(
        Guid teamId,
        AttendancePollCreateDto input,
        CancellationToken cancellationToken = default
    )
    {
        var team = await GetTeamAsync(teamId, cancellationToken);
        var match = input.MatchId.HasValue
            ? await _matchRepository.GetAsync(input.MatchId.Value, includeDetails: false, cancellationToken)
            : null;

        var poll = _pollManager.Create(team, match, CurrentUser.GetId(), new AttendancePollCreateModel(
            input.Title,
            input.Description,
            input.StartsAt,
            input.InviteeMemberIds ?? []));

        await EnsureUpcomingLimitAsync(team.Id, cancellationToken);
        await _pollRepository.InsertAsync(poll, autoSave: true, cancellationToken);
        return await BuildDtoAsync(poll, team, cancellationToken);
    }

    [Authorize(AttendancePollPermissions.Default)]
    public async Task<PagedResultDto<AttendancePollSummaryDto>> GetListAsync(
        Guid teamId,
        AttendancePollListInput input,
        CancellationToken cancellationToken = default
    )
    {
        var userId = CurrentUser.GetId();
        var team = await GetTeamAsync(teamId, cancellationToken);
        team.EnsureIsMember(userId);

        var now = Clock.Now;
        var totalCount = await _pollRepository.GetCountByTeamAsync(teamId, now, input.Upcoming, input.MatchId, cancellationToken);
        var polls = await _pollRepository.GetListByTeamAsync(
            teamId,
            now,
            input.Upcoming,
            input.MatchId,
            input.SkipCount,
            input.MaxResultCount,
            includeDetails: true,
            cancellationToken
        );
        var responses = await _responseRepository.GetListByPollsAsync(polls.Select(p => p.Id), cancellationToken);

        var items = polls
            .Select(poll => _pollMapper.ToSummaryDto(poll, team, responses, userId, now))
            .ToList();

        return new PagedResultDto<AttendancePollSummaryDto>(totalCount, items);
    }

    [Authorize(AttendancePollPermissions.Default)]
    public async Task<AttendancePollDto> GetAsync(Guid pollId, CancellationToken cancellationToken = default)
    {
        var (poll, team) = await GetPollWithTeamAsync(pollId, cancellationToken);
        team.EnsureIsMember(CurrentUser.GetId());

        return await BuildDtoAsync(poll, team, cancellationToken);
    }

    [Authorize(AttendancePollPermissions.Respond)]
    public async Task<AttendancePollDto> RespondAsync(
        Guid pollId,
        AttendanceRespondDto input,
        CancellationToken cancellationToken = default
    )
    {
        var (poll, team) = await GetPollWithTeamAsync(pollId, cancellationToken);

        var response = await _pollManager.RespondAsync(poll, team, CurrentUser.GetId(), input.Answer, cancellationToken);

        await _distributedEventBus.PublishAsync(new AttendanceRespondedEto
        {
            PollId = poll.Id,
            TeamId = poll.TeamId,
            TeamMemberId = response.TeamMemberId,
            Answer = response.Answer
        });

        return await BuildDtoAsync(poll, team, cancellationToken);
    }

    /// <summary>The head coach asks more members, e.g. players who joined after the poll was opened.</summary>
    [Authorize(AttendancePollPermissions.Manage)]
    public async Task<AttendancePollDto> AddInviteesAsync(
        Guid pollId,
        AttendanceInviteesAddDto input,
        CancellationToken cancellationToken = default
    )
    {
        var (poll, team) = await GetPollWithTeamAsync(pollId, cancellationToken);
        _pollManager.EnsureCanManage(poll, team, CurrentUser.GetId());

        _pollManager.AddInvitees(poll, team, input.MemberIds);
        await _pollRepository.UpdateAsync(poll, autoSave: true, cancellationToken);

        return await BuildDtoAsync(poll, team, cancellationToken);
    }

    [Authorize(AttendancePollPermissions.Manage)]
    public async Task CancelAsync(Guid pollId, CancellationToken cancellationToken = default)
    {
        var (poll, team) = await GetPollWithTeamAsync(pollId, cancellationToken);
        _pollManager.EnsureCanManage(poll, team, CurrentUser.GetId());

        poll.Cancel(Clock.Now);
        await _pollRepository.UpdateAsync(poll, autoSave: true, cancellationToken);
    }

    private async Task<AttendancePollDto> BuildDtoAsync(AttendancePoll poll, Team team, CancellationToken cancellationToken)
    {
        var responses = await _responseRepository.GetListByPollsAsync([poll.Id], cancellationToken);
        return _pollMapper.ToDto(poll, team, responses, CurrentUser.GetId(), Clock.Now);
    }

    private async Task<(AttendancePoll Poll, Team Team)> GetPollWithTeamAsync(Guid pollId, CancellationToken cancellationToken)
    {
        var poll = await _pollRepository.GetAsync(pollId, includeDetails: true, cancellationToken);
        var team = await GetTeamAsync(poll.TeamId, cancellationToken);
        return (poll, team);
    }

    private Task<Team> GetTeamAsync(Guid teamId, CancellationToken cancellationToken)
    {
        return _teamRepository.GetAsync(teamId, includeDetails: true, cancellationToken);
    }

    private async Task EnsureUpcomingLimitAsync(Guid teamId, CancellationToken cancellationToken)
    {
        var upcoming = await _pollRepository.GetCountByTeamAsync(teamId, Clock.Now, upcoming: true, cancellationToken: cancellationToken);
        if (upcoming >= AttendancePollConstants.MaxUpcomingPerTeam)
        {
            throw new BusinessException(ExceptionCodes.AttendancePoll.TooManyUpcoming)
                .WithData("Max", AttendancePollConstants.MaxUpcomingPerTeam);
        }
    }
}
