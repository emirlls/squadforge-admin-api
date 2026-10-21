using SquadForge.Enums;

namespace SquadForge.Dtos.Polls;

/// <param name="Type"><see cref="PollQuestionType.Award"/> or <see cref="PollQuestionType.PerformanceRating"/>.</param>
/// <param name="AwardType">For awards; <see cref="MatchAwardType.Custom"/> requires a <paramref name="Title"/>.</param>
/// <param name="Title">Optional label overriding the localized award name, e.g. "Günün kasabı".</param>
public record MatchReviewQuestionDto(PollQuestionType Type, MatchAwardType? AwardType, string? Title);
