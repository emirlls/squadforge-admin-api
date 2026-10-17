using System;
using Volo.Abp.Domain.Entities;

namespace SquadForge.Entities.Polls;

public class PollAnswer : Entity
{
    public Guid BallotId { get; private set; }
    public Guid QuestionId { get; private set; }
    public Guid CandidateMemberId { get; private set; }

    /// <summary>1-10 for rating questions, <c>null</c> for award picks.</summary>
    public int? Score { get; private set; }

    protected PollAnswer()
    {
    }

    internal PollAnswer(Guid ballotId, Guid questionId, Guid candidateMemberId, int? score)
    {
        BallotId = ballotId;
        QuestionId = questionId;
        CandidateMemberId = candidateMemberId;
        Score = score;
    }

    internal void ChangeScore(int? score)
    {
        Score = score;
    }

    public override object?[] GetKeys() => [BallotId, QuestionId, CandidateMemberId];
}
