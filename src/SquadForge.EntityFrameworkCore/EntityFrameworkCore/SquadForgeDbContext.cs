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

[ConnectionStringName(SquadForgeDbProperties.ConnectionStringName)]
public class SquadForgeDbContext : AbpDbContext<SquadForgeDbContext>, ISquadForgeDbContext
{
    public DbSet<Team> Teams { get; set; } = default!;
    public DbSet<TeamInvitation> TeamInvitations { get; set; } = default!;
    public DbSet<Lineup> Lineups { get; set; } = default!;
    public DbSet<Poll> Polls { get; set; } = default!;
    public DbSet<PollBallot> PollBallots { get; set; } = default!;
    public DbSet<Match> Matches { get; set; } = default!;
    public DbSet<AttendancePoll> AttendancePolls { get; set; } = default!;
    public DbSet<AttendanceResponse> AttendanceResponses { get; set; } = default!;
    public DbSet<ScorePrediction> ScorePredictions { get; set; } = default!;
    public DbSet<ProfilePhoto> ProfilePhotos { get; set; } = default!;
    public DbSet<PlayerProfile> PlayerProfiles { get; set; } = default!;
    public DbSet<BoardListing> BoardListings { get; set; } = default!;
    public DbSet<BoardApplication> BoardApplications { get; set; } = default!;

    public SquadForgeDbContext(DbContextOptions<SquadForgeDbContext> options)
        : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.ConfigureSquadForge();
    }
}
