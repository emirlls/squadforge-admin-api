using System;
using System.Linq;
using System.Threading.Tasks;
using SquadForge.Dtos.Lineups;
using SquadForge.Dtos.Matches;
using SquadForge.Dtos.TeamInvitations;
using SquadForge.Dtos.Teams;
using SquadForge.Enums;
using SquadForge.Security;
using SquadForge.Services.AttendancePolls;
using SquadForge.Services.Board;
using SquadForge.Services.Lineups;
using SquadForge.Services.Matches;
using SquadForge.Services.PlayerCards;
using SquadForge.Services.Polls;
using SquadForge.Services.ProfilePhotos;
using SquadForge.Services.ScorePredictions;
using SquadForge.Services.Statistics;
using SquadForge.Services.TeamInvitations;
using SquadForge.Services.Teams;
using SquadForge.Settings;

namespace SquadForge;

public abstract class SquadForgeApplicationTestBase : SquadForgeTestBase<SquadForgeApplicationTestModule>
{
    protected ITeamAppService TeamAppService => GetRequiredService<ITeamAppService>();
    protected ITeamInvitationAppService InvitationAppService => GetRequiredService<ITeamInvitationAppService>();
    protected ILineupAppService LineupAppService => GetRequiredService<ILineupAppService>();
    protected IPollAppService PollAppService => GetRequiredService<IPollAppService>();
    protected IMatchAppService MatchAppService => GetRequiredService<IMatchAppService>();
    protected IStatisticsAppService StatisticsAppService => GetRequiredService<IStatisticsAppService>();
    protected IAttendancePollAppService AttendancePollAppService => GetRequiredService<IAttendancePollAppService>();
    protected IScorePredictionAppService ScorePredictionAppService => GetRequiredService<IScorePredictionAppService>();
    protected IProfilePhotoAppService ProfilePhotoAppService => GetRequiredService<IProfilePhotoAppService>();
    protected IPlayerCardAppService PlayerCardAppService => GetRequiredService<IPlayerCardAppService>();
    protected IBoardPreferenceAppService BoardPreferenceAppService => GetRequiredService<IBoardPreferenceAppService>();
    protected IBoardListingAppService BoardListingAppService => GetRequiredService<IBoardListingAppService>();
    protected IBoardApplicationAppService BoardApplicationAppService => GetRequiredService<IBoardApplicationAppService>();

    protected void SwitchProfilePhotos(bool enabled)
    {
        GetRequiredService<InMemorySettingStore>().SetGlobal(SquadForgeSettings.ProfilePhotosEnabled, enabled.ToString().ToLowerInvariant());
    }

    protected static TestUser[] NewPlayers(string prefix, int count)
    {
        return Enumerable.Range(1, count)
            .Select(i => new TestUser(Guid.NewGuid(), $"{prefix}.{i}", prefix, i.ToString()))
            .ToArray();
    }

    /// <summary>The coach creates the team and the players join through one shared invitation link.</summary>
    protected async Task<TeamDto> CreateTeamAsync(TestUser coach, string name, params TestUser[] players)
    {
        var team = await AsUserAsync(coach, () =>
            TeamAppService.CreateAsync(new TeamCreateDto(name, null, null, null, "#0A3D91", "#FFFFFF", null)));

        return players.Length == 0 ? team : await JoinTeamAsync(coach, team.Id, players);
    }

    /// <summary>Players join an existing team through a new invitation link of its coach.</summary>
    protected async Task<TeamDto> JoinTeamAsync(TestUser coach, Guid teamId, params TestUser[] players)
    {
        var invitation = await AsUserAsync(coach, () =>
            InvitationAppService.CreateAsync(teamId, new TeamInvitationCreateDto(ValidityHours: 24, MaxUses: null)));

        foreach (var player in players)
        {
            await AsUserAsync(player, () => InvitationAppService.AcceptAsync(invitation.Token, new TeamInvitationAcceptDto(null, null)));
        }

        return await AsUserAsync(coach, () => TeamAppService.GetAsync(teamId));
    }

    /// <summary>Coach A challenges with the home team and coach B accepts with the away team.</summary>
    protected async Task<MatchDto> ScheduleMatchAsync(TeamDto home, TeamDto away, DateTime? kickoffAt = null)
    {
        var match = await AsUserAsync(TestUsers.CoachA, () => MatchAppService.CreateAsync(new MatchCreateDto(
            home.Id,
            MatchFormat.FiveASide,
            kickoffAt,
            DurationMinutes: 60,
            new MatchVenueDto("Yıldız Halı Saha", "Kadıköy, İstanbul", 40.99, 29.03),
            "Krampon değil halı saha ayakkabısı",
            InvitationValidityHours: null)));

        return await AsUserAsync(TestUsers.CoachB, () =>
            MatchAppService.AcceptInvitationAsync(match.Invitation!.Token, new MatchInvitationAcceptDto(away.Id)));
    }

    /// <summary>A complete lineup: members fill the formation's slots in squad order, the rest sit on the bench.</summary>
    protected async Task<LineupDto> CreateCompleteLineupAsync(TestUser coach, TeamDto team, string formationCode)
    {
        return await AsUserAsync(coach, async () =>
        {
            var lineup = await LineupAppService.CreateAsync(team.Id, new LineupCreateDto("Plan A", formationCode));
            var members = team.Members.Select(m => m.Id).ToList();
            var slots = lineup.Slots
                .Select((slot, index) => new LineupSlotAssignmentDto(slot.SlotIndex, members[index]))
                .ToList();

            return await LineupAppService.UpdateAsync(team.Id, lineup.Id, new LineupUpdateDto(
                lineup.Name,
                null,
                formationCode,
                slots,
                members.Skip(slots.Count).ToList(),
                members[0]));
        });
    }
}
