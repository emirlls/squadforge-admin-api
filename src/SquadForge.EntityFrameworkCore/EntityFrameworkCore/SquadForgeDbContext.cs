using Microsoft.EntityFrameworkCore;
using SquadForge.Entities.Lineups;
using SquadForge.Entities.Matches;
using SquadForge.Entities.Polls;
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
