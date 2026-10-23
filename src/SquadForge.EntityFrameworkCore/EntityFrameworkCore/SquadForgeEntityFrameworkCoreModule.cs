using Microsoft.Extensions.DependencyInjection;
using SquadForge.Entities.AttendancePolls;
using SquadForge.Entities.Board;
using SquadForge.Entities.Lineups;
using SquadForge.Entities.Matches;
using SquadForge.Entities.PlayerProfiles;
using SquadForge.Entities.Polls;
using SquadForge.Entities.ProfilePhotos;
using SquadForge.Entities.ScorePredictions;
using SquadForge.Entities.TeamInvitations;
using SquadForge.Entities.Teams;
using SquadForge.Repositories.AttendancePolls;
using SquadForge.Repositories.Board;
using SquadForge.Repositories.Lineups;
using SquadForge.Repositories.Matches;
using SquadForge.Repositories.PlayerProfiles;
using SquadForge.Repositories.Polls;
using SquadForge.Repositories.ProfilePhotos;
using SquadForge.Repositories.ScorePredictions;
using SquadForge.Repositories.TeamInvitations;
using SquadForge.Repositories.Teams;
using Volo.Abp.EntityFrameworkCore;
using Volo.Abp.Modularity;

namespace SquadForge.EntityFrameworkCore;

[DependsOn(
    typeof(SquadForgeDomainModule),
    typeof(AbpEntityFrameworkCoreModule)
)]
public class SquadForgeEntityFrameworkCoreModule : AbpModule
{
    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        context.Services.AddAbpDbContext<SquadForgeDbContext>(options =>
        {
            options.AddDefaultRepositories<ISquadForgeDbContext>();

            options.AddRepository<Team, EfCoreTeamRepository>();
            options.AddRepository<TeamInvitation, EfCoreTeamInvitationRepository>();
            options.AddRepository<Lineup, EfCoreLineupRepository>();
            options.AddRepository<Poll, EfCorePollRepository>();
            options.AddRepository<PollBallot, EfCorePollBallotRepository>();
            options.AddRepository<Match, EfCoreMatchRepository>();
            options.AddRepository<AttendancePoll, EfCoreAttendancePollRepository>();
            options.AddRepository<AttendanceResponse, EfCoreAttendanceResponseRepository>();
            options.AddRepository<ScorePrediction, EfCoreScorePredictionRepository>();
            options.AddRepository<ProfilePhoto, EfCoreProfilePhotoRepository>();
            options.AddRepository<PlayerProfile, EfCorePlayerProfileRepository>();
            options.AddRepository<BoardListing, EfCoreBoardListingRepository>();
            options.AddRepository<BoardApplication, EfCoreBoardApplicationRepository>();
        });
    }
}
