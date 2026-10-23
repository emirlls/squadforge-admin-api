using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using SquadForge.Constants;
using SquadForge.Entities.AttendancePolls;
using SquadForge.Entities.Matches;
using SquadForge.Entities.Teams;
using SquadForge.Enums;
using SquadForge.Models.AttendancePolls;
using SquadForge.Repositories.AttendancePolls;
using Volo.Abp;
using Volo.Abp.Domain.Entities;
using Volo.Abp.Domain.Services;

namespace SquadForge.Managers.AttendancePolls;

public class AttendancePollManager : DomainService
{
    private readonly IAttendanceResponseRepository _responseRepository;

    public AttendancePollManager(IAttendanceResponseRepository responseRepository)
    {
        _responseRepository = responseRepository;
    }

    /// <summary>
    /// Opens a poll for an upcoming match of the team or, without a match, for a game of its own. A match with a
    /// kick-off time sets the start time; otherwise the given one is used.
    /// </summary>
    public AttendancePoll Create(Team team, Match? match, Guid requestedByUserId, AttendancePollCreateModel model)
    {
        team.EnsureIsHeadCoach(requestedByUserId);
        if (match is not null)
        {
            EnsureUpcomingMatchOf(team, match);
        }

        var startsAt = GetValidStartTime(match?.KickoffAt ?? model.StartsAt);
        EnsureInviteesBelongTo(team, model.InviteeMemberIds);

        return new AttendancePoll(
            GuidGenerator.Create(),
            team.Id,
            match?.Id,
            model.Title,
            model.Description,
            startsAt,
            model.InviteeMemberIds,
            team.TenantId
        );
    }

    public void EnsureCanManage(AttendancePoll poll, Team team, Guid userId)
    {
        EnsureBelongsTo(poll, team);
        team.EnsureIsHeadCoach(userId);
    }

    /// <summary>Records the member's answer or replaces their previous one.</summary>
    public async Task<AttendanceResponse> RespondAsync(
        AttendancePoll poll,
        Team team,
        Guid userId,
        AttendanceAnswer answer,
        CancellationToken cancellationToken = default
    )
    {
        EnsureBelongsTo(poll, team);
        poll.EnsureAcceptsResponsesAt(Clock.Now);

        var member = team.GetMemberByUserId(userId);
        poll.EnsureIsInvited(member.Id);

        var response = await _responseRepository.FindByMemberAsync(poll.Id, member.Id, cancellationToken);
        if (response is null)
        {
            response = new AttendanceResponse(GuidGenerator.Create(), poll.Id, member.Id, userId, answer, poll.TenantId);
            return await _responseRepository.InsertAsync(response, autoSave: true, cancellationToken);
        }

        response.ChangeAnswer(answer);
        return await _responseRepository.UpdateAsync(response, autoSave: true, cancellationToken);
    }

    /// <returns>The members that were actually added; members already asked are skipped.</returns>
    public IReadOnlyList<Guid> AddInvitees(AttendancePoll poll, Team team, IReadOnlyCollection<Guid> memberIds)
    {
        EnsureBelongsTo(poll, team);
        EnsureInviteesBelongTo(team, memberIds);
        return poll.AddInvitees(memberIds, Clock.Now);
    }

    /// <summary>
    /// Keeps a match poll in step with its match: a new kick-off time moves the poll, a called-off match closes it.
    /// </summary>
    public void SyncWithMatch(AttendancePoll poll, Match match)
    {
        if (poll.MatchId != match.Id)
        {
            throw new EntityNotFoundException(typeof(AttendancePoll), poll.Id);
        }

        if (match.Status == MatchStatus.Cancelled)
        {
            if (poll.AcceptsResponsesAt(Clock.Now))
            {
                poll.Cancel(Clock.Now);
            }

            return;
        }

        if (match.KickoffAt.HasValue)
        {
            poll.Reschedule(match.KickoffAt.Value);
        }
    }

    private DateTime GetValidStartTime(DateTime? startsAt)
    {
        var now = Clock.Now;
        if (startsAt is null || startsAt <= now || startsAt > now.AddDays(AttendancePollConstants.MaxDaysAhead))
        {
            throw new BusinessException(ExceptionCodes.AttendancePoll.InvalidStartTime)
                .WithData("MaxDays", AttendancePollConstants.MaxDaysAhead);
        }

        return startsAt.Value;
    }

    private static void EnsureUpcomingMatchOf(Team team, Match match)
    {
        if (!match.IsParticipant(team.Id))
        {
            throw new BusinessException(ExceptionCodes.Match.NotParticipantCoach);
        }

        if (match.Status is not (MatchStatus.AwaitingOpponent or MatchStatus.Scheduled))
        {
            throw new BusinessException(ExceptionCodes.AttendancePoll.MatchNotUpcoming);
        }
    }

    private static void EnsureInviteesBelongTo(Team team, IEnumerable<Guid> memberIds)
    {
        foreach (var memberId in memberIds)
        {
            if (!team.HasMember(memberId))
            {
                throw new BusinessException(ExceptionCodes.AttendancePoll.InviteeNotInTeam).WithData("MemberId", memberId);
            }
        }
    }

    private static void EnsureBelongsTo(AttendancePoll poll, Team team)
    {
        if (poll.TeamId != team.Id)
        {
            throw new EntityNotFoundException(typeof(AttendancePoll), poll.Id);
        }
    }
}
