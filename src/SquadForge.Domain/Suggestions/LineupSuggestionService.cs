using System;
using System.Collections.Generic;
using System.Linq;
using SquadForge.Constants;
using SquadForge.Entities.Teams;
using SquadForge.Enums;
using SquadForge.Extensions;
using SquadForge.Formations;
using SquadForge.Models.Lineups;
using SquadForge.Ratings;
using Volo.Abp.Domain.Services;

namespace SquadForge.Suggestions;

/// <summary>
/// Picks the best starting line-up for a formation from the players who showed up, the way a coach would:
/// voted skill ratings decide, and players are nudged towards the positions they like to play.
/// </summary>
public class LineupSuggestionService : DomainService
{
    private const decimal PrimaryPositionBonus = 1.0m;
    private const decimal SecondaryPositionBonus = 0.5m;
    private const decimal SameLineBonus = 0.25m;

    /// <summary>Dedicated keepers rarely want to play outfield in halı saha.</summary>
    private const decimal GoalkeeperOutfieldPenalty = 1.0m;

    private readonly IPlayerRatingCalculator _ratingCalculator;

    public LineupSuggestionService(IPlayerRatingCalculator ratingCalculator)
    {
        _ratingCalculator = ratingCalculator;
    }

    public LineupSuggestion Suggest(FormationDefinition formation, IReadOnlyCollection<TeamMember> availablePlayers)
    {
        var players = availablePlayers.ToList();
        var skillProfiles = players.Select(p => p.GetSkillProfile()).ToList();
        var slots = formation.Slots.OrderBy(s => s.Index).ToList();

        var fitScores = new double[slots.Count, players.Count];
        for (var slot = 0; slot < slots.Count; slot++)
        {
            for (var player = 0; player < players.Count; player++)
            {
                fitScores[slot, player] = (double)GetFitScore(players[player], skillProfiles[player], slots[slot].Position);
            }
        }

        var assignment = OptimalAssignmentSolver.Maximize(fitScores);

        var suggestedSlots = slots.Select((slot, index) =>
        {
            var playerIndex = assignment[index];
            return playerIndex < 0
                ? new SuggestedSlot(slot.Index, slot.Position, null, null)
                : new SuggestedSlot(
                    slot.Index,
                    slot.Position,
                    players[playerIndex].Id,
                    _ratingCalculator.CalculateForPosition(skillProfiles[playerIndex], slot.Position));
        }).ToList();

        var starterIds = suggestedSlots.Where(s => s.TeamMemberId.HasValue).Select(s => s.TeamMemberId!.Value).ToHashSet();
        var substitutes = players
            .Where(p => !starterIds.Contains(p.Id))
            .OrderByDescending(_ratingCalculator.CalculateOverall)
            .Take(LineupConstants.MaxSubstitutes)
            .Select(p => p.Id)
            .ToList();

        var starterRatings = suggestedSlots.Where(s => s.Rating.HasValue).Select(s => s.Rating!.Value).ToList();
        var teamStrength = starterRatings.Count == 0 ? 0 : Math.Round(starterRatings.Average(), 2);

        return new LineupSuggestion(formation.Code, suggestedSlots, substitutes, teamStrength);
    }

    private decimal GetFitScore(TeamMember player, IReadOnlyDictionary<SkillAttribute, decimal> skills, PlayerPosition slotPosition)
    {
        var score = _ratingCalculator.CalculateForPosition(skills, slotPosition);

        if (player.PrimaryPosition == slotPosition)
        {
            score += PrimaryPositionBonus;
        }
        else if (player.SecondaryPosition == slotPosition)
        {
            score += SecondaryPositionBonus;
        }
        else if (player.PrimaryPosition.HasValue && player.PrimaryPosition.Value.GetLine() == slotPosition.GetLine())
        {
            score += SameLineBonus;
        }

        if (player.PrimaryPosition == PlayerPosition.Goalkeeper && slotPosition != PlayerPosition.Goalkeeper)
        {
            score -= GoalkeeperOutfieldPenalty;
        }

        return score;
    }
}
