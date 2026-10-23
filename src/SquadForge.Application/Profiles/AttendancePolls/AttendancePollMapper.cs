using System;
using System.Collections.Generic;
using System.Linq;
using SquadForge.Dtos.AttendancePolls;
using SquadForge.Entities.AttendancePolls;
using SquadForge.Entities.Teams;
using SquadForge.Enums;
using Volo.Abp.DependencyInjection;

namespace SquadForge.Profiles.AttendancePolls;

/// <summary>
/// Turns a poll and its answers into what the team sees: every asked member with their answer, the counts and the
/// current user's own answer. Answers of members who left the team are not shown.
/// </summary>
public class AttendancePollMapper : ITransientDependency
{
    public AttendancePollDto ToDto(
        AttendancePoll poll,
        Team team,
        IReadOnlyCollection<AttendanceResponse> responses,
        Guid currentUserId,
        DateTime now)
    {
        var sheet = BuildSheet(poll, team, responses, currentUserId, now);
        return new AttendancePollDto(
            poll.Id,
            poll.TeamId,
            poll.MatchId,
            poll.Title,
            poll.Description,
            poll.StartsAt,
            poll.IsForWholeTeam,
            poll.IsCancelled,
            sheet.CanRespond,
            sheet.MyAnswer,
            sheet.Counts,
            sheet.Members,
            poll.CreationTime
        );
    }

    public AttendancePollSummaryDto ToSummaryDto(
        AttendancePoll poll,
        Team team,
        IReadOnlyCollection<AttendanceResponse> responses,
        Guid currentUserId,
        DateTime now)
    {
        var sheet = BuildSheet(poll, team, responses, currentUserId, now);
        return new AttendancePollSummaryDto(
            poll.Id,
            poll.TeamId,
            poll.MatchId,
            poll.Title,
            poll.StartsAt,
            poll.IsCancelled,
            sheet.CanRespond,
            sheet.MyAnswer,
            sheet.Counts,
            poll.CreationTime
        );
    }

    private static AttendanceSheet BuildSheet(
        AttendancePoll poll,
        Team team,
        IReadOnlyCollection<AttendanceResponse> responses,
        Guid currentUserId,
        DateTime now)
    {
        var responsesByMember = responses.Where(r => r.PollId == poll.Id).ToDictionary(r => r.TeamMemberId);
        var members = poll.GetAudience(team)
            .Select(member =>
            {
                var response = responsesByMember.GetValueOrDefault(member.Id);
                return new AttendanceMemberDto(
                    member.Id,
                    member.DisplayName,
                    member.ShirtNumber,
                    response?.Answer,
                    response?.LastModificationTime ?? response?.CreationTime);
            })
            .OrderBy(m => m.DisplayName, StringComparer.CurrentCulture)
            .ToList();

        var me = team.FindMemberByUserId(currentUserId);
        var myAnswer = me is null ? null : responsesByMember.GetValueOrDefault(me.Id)?.Answer;
        var canRespond = me is not null && poll.IsInvited(me.Id) && poll.AcceptsResponsesAt(now);

        return new AttendanceSheet(members, Count(members), myAnswer, canRespond);
    }

    private static AttendanceCountsDto Count(IReadOnlyCollection<AttendanceMemberDto> members)
    {
        return new AttendanceCountsDto(
            members.Count(m => m.Answer == AttendanceAnswer.Yes),
            members.Count(m => m.Answer == AttendanceAnswer.No),
            members.Count(m => m.Answer == AttendanceAnswer.Maybe),
            members.Count(m => m.Answer is null));
    }

    private sealed record AttendanceSheet(
        IReadOnlyList<AttendanceMemberDto> Members,
        AttendanceCountsDto Counts,
        AttendanceAnswer? MyAnswer,
        bool CanRespond);
}
