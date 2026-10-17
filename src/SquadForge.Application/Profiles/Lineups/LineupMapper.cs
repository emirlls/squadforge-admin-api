using System;
using System.Collections.Generic;
using System.Linq;
using Riok.Mapperly.Abstractions;
using SquadForge.Dtos.Lineups;
using SquadForge.Entities.Lineups;
using SquadForge.Entities.Teams;
using SquadForge.Enums;
using SquadForge.Extensions;
using SquadForge.Formations;
using SquadForge.Models.Lineups;
using SquadForge.Ratings;
using Volo.Abp.DependencyInjection;

namespace SquadForge.Profiles.Lineups;

[Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
public partial class LineupMapper : ITransientDependency
{
    private readonly IPlayerRatingCalculator _ratingCalculator;

    public LineupMapper(IPlayerRatingCalculator ratingCalculator)
    {
        _ratingCalculator = ratingCalculator;
    }

    public partial LineupSummaryDto ToSummaryDto(Lineup lineup);

    public LineupDto ToDto(Lineup lineup, Team team)
    {
        var slots = lineup.Slots
            .Select(slot => ToSlotDto(slot.SlotIndex, slot.Position, slot.X, slot.Y, slot.TeamMemberId, team))
            .ToList();

        var substitutes = lineup.Substitutes
            .Select(substitute => ToSubstituteDto(substitute.Order, substitute.TeamMemberId, team))
            .OfType<LineupSubstituteDto>()
            .ToList();

        return new LineupDto(
            lineup.Id,
            lineup.TeamId,
            lineup.Name,
            lineup.FormationCode,
            lineup.Format,
            lineup.CaptainMemberId,
            lineup.Notes,
            lineup.IsComplete,
            CalculateTeamStrength(slots),
            slots,
            substitutes,
            lineup.LastModificationTime
        );
    }

    public LineupSuggestionDto ToSuggestionDto(LineupSuggestion suggestion, FormationDefinition formation, Team team)
    {
        var slotDefinitions = formation.Slots.ToDictionary(s => s.Index);
        var slots = suggestion.Slots
            .Select(slot =>
            {
                var definition = slotDefinitions[slot.SlotIndex];
                return ToSlotDto(slot.SlotIndex, slot.Position, definition.X, definition.Y, slot.TeamMemberId, team);
            })
            .ToList();

        var substitutes = suggestion.SubstituteMemberIds
            .Select((memberId, index) => ToSubstituteDto(index + 1, memberId, team))
            .OfType<LineupSubstituteDto>()
            .ToList();

        return new LineupSuggestionDto(suggestion.FormationCode, suggestion.TeamStrength, slots, substitutes);
    }

    private LineupSlotDto ToSlotDto(int slotIndex, PlayerPosition position, double x, double y, Guid? memberId, Team team)
    {
        var member = memberId.HasValue ? team.Members.FirstOrDefault(m => m.Id == memberId.Value) : null;

        return new LineupSlotDto(
            slotIndex,
            position,
            position.GetAbbreviation(),
            x,
            y,
            member?.Id,
            member?.DisplayName,
            member?.ShirtNumber,
            member is null ? null : _ratingCalculator.CalculateForPosition(member.GetSkillProfile(), position)
        );
    }

    private LineupSubstituteDto? ToSubstituteDto(int order, Guid memberId, Team team)
    {
        var member = team.Members.FirstOrDefault(m => m.Id == memberId);
        return member is null
            ? null
            : new LineupSubstituteDto(order, member.Id, member.DisplayName, member.ShirtNumber, _ratingCalculator.CalculateOverall(member));
    }

    private static decimal CalculateTeamStrength(IReadOnlyCollection<LineupSlotDto> slots)
    {
        var ratings = slots.Where(s => s.Rating.HasValue).Select(s => s.Rating!.Value).ToList();
        return ratings.Count == 0 ? 0 : Math.Round(ratings.Average(), 2);
    }
}
