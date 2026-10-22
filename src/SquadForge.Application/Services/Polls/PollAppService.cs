using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using SquadForge.Constants;
using SquadForge.Dtos.Polls;
using SquadForge.Entities.Polls;
using SquadForge.Entities.Teams;
using SquadForge.Enums;
using SquadForge.Etos.Polls;
using SquadForge.Managers.Matches;
using SquadForge.Managers.Polls;
using SquadForge.Models.Polls;
using SquadForge.Permissions.Polls;
using SquadForge.Profiles.Polls;
using SquadForge.Repositories.Matches;
using SquadForge.Repositories.Polls;
using SquadForge.Repositories.Teams;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.EventBus.Distributed;
using Volo.Abp.Users;

namespace SquadForge.Services.Polls;

[Authorize]
public class PollAppService : SquadForgeAppService, IPollAppService
{
    private readonly ITeamRepository _teamRepository;
    private readonly IMatchRepository _matchRepository;
    private readonly IPollRepository _pollRepository;
    private readonly IPollBallotRepository _ballotRepository;
    private readonly PollManager _pollManager;
    private readonly MatchManager _matchManager;
    private readonly PollMapper _pollMapper;
    private readonly IDistributedEventBus _distributedEventBus;

    public PollAppService(
        ITeamRepository teamRepository,
        IMatchRepository matchRepository,
        IPollRepository pollRepository,
        IPollBallotRepository ballotRepository,
        PollManager pollManager,
        MatchManager matchManager,
        PollMapper pollMapper,
        IDistributedEventBus distributedEventBus
    )
    {
        _teamRepository = teamRepository;
        _matchRepository = matchRepository;
        _pollRepository = pollRepository;
        _ballotRepository = ballotRepository;
        _pollManager = pollManager;
        _matchManager = matchManager;
        _pollMapper = pollMapper;
        _distributedEventBus = distributedEventBus;
    }

    [Authorize(PollPermissions.Create)]
    public async Task<PollDto> CreateSkillAssessmentAsync(
        Guid teamId,
        SkillAssessmentPollCreateDto input,
        CancellationToken cancellationToken = default
    )
    {
        var team = await GetTeamAsync(teamId, cancellationToken);
        var attributes = input.Attributes is { Count: > 0 } ? input.Attributes : Enum.GetValues<SkillAttribute>();

        var model = new PollCreateModel(
            input.Title,
            input.Description,
            input.ClosesAt,
            input.CandidateMemberIds,
            attributes.Select(a => new PollQuestionModel(PollQuestionType.SkillRating, null, a, null)).ToList(),
            input.RestrictVotingToCandidates
        );

        await EnsureOpenPollLimitAsync(team.Id, cancellationToken);
        var poll = await _pollManager.CreateSkillAssessmentAsync(team, CurrentUser.GetId(), model);
        await _pollRepository.InsertAsync(poll, autoSave: true, cancellationToken);

        return await BuildPollDtoAsync(poll, team, cancellationToken);
    }

    [Authorize(PollPermissions.Create)]
    public async Task<PollDto> CreateMatchReviewAsync(
        Guid matchId,
        MatchReviewPollCreateDto input,
        CancellationToken cancellationToken = default
    )
    {
        var userId = CurrentUser.GetId();
        var match = await _matchRepository.GetAsync(matchId, includeDetails: true, cancellationToken);
        var team = await _matchManager.GetActingTeamAsync(match, userId, includeDetails: true, cancellationToken);

        var model = new PollCreateModel(
            input.Title,
            input.Description,
            input.ClosesAt,
            input.CandidateMemberIds ?? [],
            input.Questions.Select(q => new PollQuestionModel(q.Type, q.Title, null, q.AwardType)).ToList(),
            input.RestrictVotingToCandidates
        );

        await EnsureOpenPollLimitAsync(team.Id, cancellationToken);
        var poll = await _pollManager.CreateMatchReviewAsync(team, match, userId, model);
        await _pollRepository.InsertAsync(poll, autoSave: true, cancellationToken);

        return await BuildPollDtoAsync(poll, team, cancellationToken);
    }

    [Authorize(PollPermissions.Default)]
    public async Task<PagedResultDto<PollSummaryDto>> GetListAsync(
        Guid teamId,
        PollListInput input,
        CancellationToken cancellationToken = default
    )
    {
        var userId = CurrentUser.GetId();
        var team = await _teamRepository.GetAsync(teamId, includeDetails: true, cancellationToken);
        team.EnsureIsMember(userId);

        var totalCount = await _pollRepository.GetCountByTeamAsync(teamId, input.Status, input.Purpose, input.MatchId, cancellationToken);
        var polls = await _pollRepository.GetListByTeamAsync(
            teamId,
            input.Status,
            input.Purpose,
            input.MatchId,
            input.SkipCount,
            input.MaxResultCount,
            includeDetails: true,
            cancellationToken
        );

        var pollIds = polls.Select(p => p.Id).ToList();
        var ballotCounts = await _ballotRepository.CountByPollsAsync(pollIds, cancellationToken);
        var votedPollIds = (await _ballotRepository.GetVotedPollIdsAsync(pollIds, userId, cancellationToken)).ToHashSet();

        var items = polls
            .Select(p => _pollMapper.ToSummaryDto(p, ballotCounts.GetValueOrDefault(p.Id), votedPollIds.Contains(p.Id)))
            .ToList();

        return new PagedResultDto<PollSummaryDto>(totalCount, items);
    }

    [Authorize(PollPermissions.Default)]
    public async Task<PollDto> GetAsync(Guid pollId, CancellationToken cancellationToken = default)
    {
        var (poll, team) = await GetPollWithTeamAsync(pollId, cancellationToken);
        team.EnsureIsMember(CurrentUser.GetId());

        return await BuildPollDtoAsync(poll, team, cancellationToken);
    }

    [Authorize(PollPermissions.Vote)]
    public async Task<PollDto> SubmitBallotAsync(
        Guid pollId,
        PollBallotSubmitDto input,
        CancellationToken cancellationToken = default
    )
    {
        var (poll, team) = await GetPollWithTeamAsync(pollId, cancellationToken);

        await _pollManager.SubmitBallotAsync(
            poll,
            team,
            CurrentUser.GetId(),
            input.Answers.Select(_pollMapper.ToModel).ToList(),
            cancellationToken
        );

        await _distributedEventBus.PublishAsync(new PollBallotSubmittedEto
        {
            PollId = poll.Id,
            TeamId = poll.TeamId,
            BallotCount = await _ballotRepository.CountByPollAsync(poll.Id, cancellationToken)
        });

        return await BuildPollDtoAsync(poll, team, cancellationToken);
    }

    [Authorize(PollPermissions.Manage)]
    public async Task<PollDto> ExtendDeadlineAsync(
        Guid pollId,
        PollDeadlineUpdateDto input,
        CancellationToken cancellationToken = default
    )
    {
        var (poll, team) = await GetPollWithTeamAsync(pollId, cancellationToken);
        _pollManager.EnsureCanManage(poll, team, CurrentUser.GetId());

        await _pollManager.ExtendDeadlineAsync(poll, input.ClosesAt);
        await _pollRepository.UpdateAsync(poll, autoSave: true, cancellationToken);

        return await BuildPollDtoAsync(poll, team, cancellationToken);
    }

    /// <summary>The head coach can add squad members to a poll that is still open, e.g. players who joined since.</summary>
    [Authorize(PollPermissions.Manage)]
    public async Task<PollDto> AddCandidatesAsync(
        Guid pollId,
        PollCandidatesAddDto input,
        CancellationToken cancellationToken = default
    )
    {
        var (poll, team) = await GetPollWithTeamAsync(pollId, cancellationToken);
        _pollManager.EnsureCanManage(poll, team, CurrentUser.GetId());

        _pollManager.AddCandidates(poll, team, input.MemberIds);
        await _pollRepository.UpdateAsync(poll, autoSave: true, cancellationToken);

        return await BuildPollDtoAsync(poll, team, cancellationToken);
    }

    /// <summary>The head coach can close a poll early; otherwise it closes itself at its deadline.</summary>
    [Authorize(PollPermissions.Manage)]
    public async Task<PollResultDto> CloseAsync(Guid pollId, CancellationToken cancellationToken = default)
    {
        var (poll, team) = await GetPollWithTeamAsync(pollId, cancellationToken);
        _pollManager.EnsureCanManage(poll, team, CurrentUser.GetId());

        await _pollManager.CloseAsync(poll, cancellationToken);
        await _pollRepository.UpdateAsync(poll, autoSave: true, cancellationToken);

        var ballotCount = await _ballotRepository.CountByPollAsync(poll.Id, cancellationToken);
        return _pollMapper.ToResultDto(poll, team, ballotCount);
    }

    [Authorize(PollPermissions.Manage)]
    public async Task CancelAsync(Guid pollId, CancellationToken cancellationToken = default)
    {
        var (poll, team) = await GetPollWithTeamAsync(pollId, cancellationToken);
        _pollManager.EnsureCanManage(poll, team, CurrentUser.GetId());

        poll.Cancel(Clock.Now);
        await _pollRepository.UpdateAsync(poll, autoSave: true, cancellationToken);
    }

    [Authorize(PollPermissions.Default)]
    public async Task<PollResultDto> GetResultsAsync(Guid pollId, CancellationToken cancellationToken = default)
    {
        var (poll, team) = await GetPollWithTeamAsync(pollId, cancellationToken);
        team.EnsureIsMember(CurrentUser.GetId());

        if (poll.Status != PollStatus.Closed)
        {
            throw new BusinessException(ExceptionCodes.Poll.ResultsNotAvailable);
        }

        var ballotCount = await _ballotRepository.CountByPollAsync(poll.Id, cancellationToken);
        return _pollMapper.ToResultDto(poll, team, ballotCount);
    }

    private async Task<PollDto> BuildPollDtoAsync(Poll poll, Team team, CancellationToken cancellationToken)
    {
        var userId = CurrentUser.GetId();
        var ballotCount = await _ballotRepository.CountByPollAsync(poll.Id, cancellationToken);
        var myBallot = await _ballotRepository.FindByVoterAsync(poll.Id, userId, includeDetails: true, cancellationToken);

        var voter = team.FindMemberByUserId(userId);
        var canVote = voter is not null
                      && poll.Status == PollStatus.Open
                      && Clock.Now < poll.ClosesAt
                      && (!poll.RestrictVotingToCandidates || poll.IsCandidate(voter.Id));

        return _pollMapper.ToDto(poll, team, ballotCount, canVote, myBallot);
    }

    private async Task<(Poll Poll, Team Team)> GetPollWithTeamAsync(Guid pollId, CancellationToken cancellationToken)
    {
        var poll = await _pollRepository.GetAsync(pollId, includeDetails: true, cancellationToken);
        var team = await GetTeamAsync(poll.TeamId, cancellationToken);
        return (poll, team);
    }

    private Task<Team> GetTeamAsync(Guid teamId, CancellationToken cancellationToken)
    {
        return _teamRepository.GetAsync(teamId, includeDetails: true, cancellationToken);
    }

    private async Task EnsureOpenPollLimitAsync(Guid teamId, CancellationToken cancellationToken)
    {
        var openCount = await _pollRepository.GetCountByTeamAsync(teamId, PollStatus.Open, cancellationToken: cancellationToken);
        if (openCount >= PollConstants.MaxOpenPerTeam)
        {
            throw new BusinessException(ExceptionCodes.Poll.TooManyOpen).WithData("Max", PollConstants.MaxOpenPerTeam);
        }
    }
}
