using System;
using SquadForge.Constants;
using SquadForge.Enums;
using SquadForge.Models.Matches;
using Volo.Abp;
using Volo.Abp.Domain.Entities;

namespace SquadForge.Entities.Matches;

/// <summary>
/// A line of the submitted team sheet (maç kadrosu). Names and numbers are snapshots, so match history
/// stays correct even after a player leaves the team or changes their shirt number.
/// </summary>
public class MatchParticipant : Entity
{
    public Guid MatchId { get; private set; }
    public Guid TeamId { get; private set; }
    public Guid TeamMemberId { get; private set; }
    public Guid UserId { get; private set; }
    public string DisplayName { get; private set; } = default!;
    public int? ShirtNumber { get; private set; }
    public PlayerPosition? Position { get; private set; }
    public bool IsStarter { get; private set; }
    public bool IsCaptain { get; private set; }

    protected MatchParticipant()
    {
    }

    internal MatchParticipant(Guid matchId, Guid teamId, MatchParticipantModel model)
    {
        MatchId = matchId;
        TeamId = teamId;
        TeamMemberId = model.TeamMemberId;
        Update(model);
    }

    internal void Update(MatchParticipantModel model)
    {
        UserId = model.UserId;
        DisplayName = Check.NotNullOrWhiteSpace(model.DisplayName, nameof(model.DisplayName), TeamConstants.DisplayNameMaxLength);
        ShirtNumber = model.ShirtNumber;
        Position = model.Position;
        IsStarter = model.IsStarter;
        IsCaptain = model.IsCaptain;
    }

    public override object?[] GetKeys() => [MatchId, TeamMemberId];
}
