using System;
using System.Collections.Generic;
using System.Linq;
using SquadForge.Models.Polls;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace SquadForge.Entities.Polls;

/// <summary>
/// One voter's answers to a poll. A voter has a single ballot per poll and may change it until the poll closes.
/// </summary>
public class PollBallot : AuditedAggregateRoot<Guid>, IMultiTenant
{
    public Guid? TenantId { get; private set; }
    public Guid PollId { get; private set; }
    public Guid VoterUserId { get; private set; }
    public Guid VoterMemberId { get; private set; }

    private readonly List<PollAnswer> _answers = new();
    public IReadOnlyCollection<PollAnswer> Answers => _answers.AsReadOnly();

    protected PollBallot()
    {
    }

    internal PollBallot(Guid id, Guid pollId, Guid voterUserId, Guid voterMemberId, Guid? tenantId = null)
        : base(id)
    {
        TenantId = tenantId;
        PollId = pollId;
        VoterUserId = voterUserId;
        VoterMemberId = voterMemberId;
    }

    /// <summary>Answers must already be validated by <see cref="Poll.ValidateBallot"/>.</summary>
    internal void ReplaceAnswers(IReadOnlyCollection<PollAnswerModel> answers)
    {
        _answers.RemoveAll(existing => !answers.Any(answer => IsSameAnswer(existing, answer)));

        foreach (var answer in answers)
        {
            var existing = _answers.FirstOrDefault(a => IsSameAnswer(a, answer));
            if (existing is null)
            {
                _answers.Add(new PollAnswer(Id, answer.QuestionId, answer.CandidateMemberId, answer.Score));
            }
            else
            {
                existing.ChangeScore(answer.Score);
            }
        }
    }

    private static bool IsSameAnswer(PollAnswer existing, PollAnswerModel answer)
    {
        return existing.QuestionId == answer.QuestionId && existing.CandidateMemberId == answer.CandidateMemberId;
    }
}
