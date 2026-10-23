using System.Linq;
using Microsoft.EntityFrameworkCore;
using SquadForge.Entities.AttendancePolls;
using SquadForge.Entities.Lineups;
using SquadForge.Entities.Matches;
using SquadForge.Entities.Polls;
using SquadForge.Entities.Teams;

namespace SquadForge.Extensions;

/// <summary>Aggregate "details" = its child collections; one place defines what a full aggregate is.</summary>
public static class SquadForgeQueryableExtensions
{
    public static IQueryable<Team> IncludeDetails(this IQueryable<Team> query, bool include = true)
    {
        return !include
            ? query
            : query.Include(t => t.Members).ThenInclude(m => m.SkillRatings).AsSplitQuery();
    }

    public static IQueryable<Lineup> IncludeDetails(this IQueryable<Lineup> query, bool include = true)
    {
        return !include
            ? query
            : query.Include(l => l.Slots).Include(l => l.Substitutes).AsSplitQuery();
    }

    public static IQueryable<Poll> IncludeDetails(this IQueryable<Poll> query, bool include = true)
    {
        return !include
            ? query
            : query.Include(p => p.Questions).Include(p => p.Candidates).Include(p => p.Results).AsSplitQuery();
    }

    public static IQueryable<PollBallot> IncludeDetails(this IQueryable<PollBallot> query, bool include = true)
    {
        return !include ? query : query.Include(b => b.Answers);
    }

    public static IQueryable<Match> IncludeDetails(this IQueryable<Match> query, bool include = true)
    {
        return !include ? query : query.Include(m => m.Participants);
    }

    public static IQueryable<AttendancePoll> IncludeDetails(this IQueryable<AttendancePoll> query, bool include = true)
    {
        return !include ? query : query.Include(p => p.Invitees);
    }
}
