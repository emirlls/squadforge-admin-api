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
using SquadForge.Extensions;
using Volo.Abp.Data;
using Volo.Abp.DependencyInjection;
using Volo.Abp.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore.DistributedEvents;
using Volo.Abp.Identity;
using Volo.Abp.Identity.EntityFrameworkCore;
using Volo.Abp.OpenIddict.Applications;
using Volo.Abp.OpenIddict.Authorizations;
using Volo.Abp.OpenIddict.EntityFrameworkCore;
using Volo.Abp.OpenIddict.Scopes;
using Volo.Abp.OpenIddict.Tokens;
using Volo.Abp.PermissionManagement;
using Volo.Abp.PermissionManagement.EntityFrameworkCore;
using Volo.Abp.SettingManagement;
using Volo.Abp.SettingManagement.EntityFrameworkCore;

namespace SquadForge.EntityFrameworkCore;

/// <summary>
/// The host's single DbContext: it replaces the module contexts at runtime (one connection and one
/// transaction per unit of work) and is the context migrations are generated from.
/// It also holds the transactional event outbox and inbox: distributed events are saved in the same
/// transaction as the change that raised them, and incoming events are recorded before they are handled.
/// Every table is snake_case and ABP module tables carry no "Abp" prefix (see <see cref="AbpModuleTableNames"/>).
/// </summary>
[ReplaceDbContext(typeof(ISquadForgeDbContext))]
[ReplaceDbContext(typeof(IIdentityDbContext))]
[ReplaceDbContext(typeof(IOpenIddictDbContext))]
[ReplaceDbContext(typeof(IPermissionManagementDbContext))]
[ReplaceDbContext(typeof(ISettingManagementDbContext))]
[ConnectionStringName("Default")]
public class SquadForgeHttpApiHostDbContext :
    AbpDbContext<SquadForgeHttpApiHostDbContext>,
    ISquadForgeDbContext,
    IIdentityDbContext,
    IOpenIddictDbContext,
    IPermissionManagementDbContext,
    ISettingManagementDbContext,
    IHasEventOutbox,
    IHasEventInbox
{
    // Transactional outbox / inbox for distributed events
    public DbSet<OutgoingEventRecord> OutgoingEvents { get; set; } = default!;
    public DbSet<IncomingEventRecord> IncomingEvents { get; set; } = default!;

    // SquadForge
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

    // Identity
    public DbSet<IdentityUser> Users { get; set; } = default!;
    public DbSet<IdentityRole> Roles { get; set; } = default!;
    public DbSet<IdentityClaimType> ClaimTypes { get; set; } = default!;
    public DbSet<OrganizationUnit> OrganizationUnits { get; set; } = default!;
    public DbSet<IdentitySecurityLog> SecurityLogs { get; set; } = default!;
    public DbSet<IdentityLinkUser> LinkUsers { get; set; } = default!;
    public DbSet<IdentityUserDelegation> UserDelegations { get; set; } = default!;
    public DbSet<IdentitySession> Sessions { get; set; } = default!;

    // OpenIddict
    public DbSet<OpenIddictApplication> Applications { get; set; } = default!;
    public DbSet<OpenIddictAuthorization> Authorizations { get; set; } = default!;
    public DbSet<OpenIddictScope> Scopes { get; set; } = default!;
    public DbSet<OpenIddictToken> Tokens { get; set; } = default!;

    // Permission management
    public DbSet<PermissionGroupDefinitionRecord> PermissionGroups { get; set; } = default!;
    public DbSet<PermissionDefinitionRecord> Permissions { get; set; } = default!;
    public DbSet<PermissionGrant> PermissionGrants { get; set; } = default!;
    public DbSet<ResourcePermissionGrant> ResourcePermissionGrants { get; set; } = default!;

    // Setting management
    public DbSet<Setting> Settings { get; set; } = default!;
    public DbSet<SettingDefinitionRecord> SettingDefinitionRecords { get; set; } = default!;

    static SquadForgeHttpApiHostDbContext()
    {
        AbpModuleTableNames.Configure();
    }

    public SquadForgeHttpApiHostDbContext(DbContextOptions<SquadForgeHttpApiHostDbContext> options)
        : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.ConfigurePermissionManagement();
        builder.ConfigureSettingManagement();
        builder.ConfigureIdentity();
        builder.ConfigureOpenIddict();
        builder.ConfigureEventOutbox();
        builder.ConfigureEventInbox();
        builder.ConfigureSquadForge();

        // ABP module tables follow the same PostgreSQL convention as the module: users, permission_grants ...
        builder.ApplySnakeCaseNamingToAllTables();
    }
}
