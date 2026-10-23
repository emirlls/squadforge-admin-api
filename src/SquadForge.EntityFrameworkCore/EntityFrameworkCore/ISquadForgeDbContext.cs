using Microsoft.EntityFrameworkCore;
using SquadForge.Entities.AttendancePolls;
using SquadForge.Entities.Board;
using SquadForge.Entities.PlayerProfiles;
using SquadForge.Entities.Lineups;
using SquadForge.Entities.Matches;
using SquadForge.Entities.Polls;
using SquadForge.Entities.ProfilePhotos;
using SquadForge.Entities.ScorePredictions;
using SquadForge.Entities.TeamInvitations;
using SquadForge.Entities.Teams;
using Volo.Abp.Data;
using Volo.Abp.EntityFrameworkCore;

namespace SquadForge.EntityFrameworkCore;

/// <summary>
/// Repositories depend on this interface rather than the concrete context, so a host application can
/// merge the module into its own DbContext with <c>[ReplaceDbContext(typeof(ISquadForgeDbContext))]</c>.
/// </summary>
[ConnectionStringName(SquadForgeDbProperties.ConnectionStringName)]
public interface ISquadForgeDbContext : IEfCoreDbContext
{
    DbSet<Team> Teams { get; }
    DbSet<TeamInvitation> TeamInvitations { get; }
    DbSet<Lineup> Lineups { get; }
    DbSet<Poll> Polls { get; }
    DbSet<PollBallot> PollBallots { get; }
    DbSet<Match> Matches { get; }
    DbSet<AttendancePoll> AttendancePolls { get; }
    DbSet<AttendanceResponse> AttendanceResponses { get; }
    DbSet<ScorePrediction> ScorePredictions { get; }
    DbSet<ProfilePhoto> ProfilePhotos { get; }
    DbSet<PlayerProfile> PlayerProfiles { get; }
    DbSet<BoardListing> BoardListings { get; }
    DbSet<BoardApplication> BoardApplications { get; }
}
