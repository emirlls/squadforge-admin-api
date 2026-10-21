using System;
using SquadForge.Models.Polls;
using Volo.Abp.Domain.Entities;

namespace SquadForge.Entities.Polls;

/// <summary>Frozen outcome of one candidate on one question, written when the poll closes.</summary>
public class PollQuestionResult : Entity
{
    public Guid PollId { get; private set; }
    public Guid QuestionId { get; private set; }
    public Guid CandidateMemberId { get; private set; }
    public int VoteCount { get; private set; }
    public decimal? AverageScore { get; private set; }
    public int Rank { get; private set; }
    public bool IsWinner { get; private set; }

    protected PollQuestionResult()
    {
    }

    internal PollQuestionResult(Guid pollId, PollQuestionOutcome outcome)
    {
        PollId = pollId;
        QuestionId = outcome.QuestionId;
        CandidateMemberId = outcome.CandidateMemberId;
        VoteCount = outcome.VoteCount;
        AverageScore = outcome.AverageScore;
        Rank = outcome.Rank;
        IsWinner = outcome.IsWinner;
    }

    public override object?[] GetKeys() => [PollId, QuestionId, CandidateMemberId];
}
