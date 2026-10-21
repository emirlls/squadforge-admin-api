using System;
using SquadForge.Constants;
using SquadForge.Enums;
using SquadForge.Extensions;
using SquadForge.Models.Polls;
using Volo.Abp;
using Volo.Abp.Domain.Entities;

namespace SquadForge.Entities.Polls;

public class PollQuestion : Entity<Guid>
{
    public Guid PollId { get; private set; }
    public int Order { get; private set; }
    public PollQuestionType Type { get; private set; }

    /// <summary>Optional label; clients fall back to the localized attribute / award name.</summary>
    public string? Title { get; private set; }

    public SkillAttribute? SkillAttribute { get; private set; }
    public MatchAwardType? AwardType { get; private set; }

    /// <summary>Rating questions collect a 1-10 score per candidate; award questions collect a single pick.</summary>
    public bool IsScored => Type is PollQuestionType.SkillRating or PollQuestionType.PerformanceRating;

    protected PollQuestion()
    {
    }

    internal PollQuestion(Guid id, Guid pollId, int order, PollQuestionModel model)
        : base(id)
    {
        PollId = pollId;
        Order = order;
        Type = model.Type;
        Title = Check.Length(model.Title.TrimToNull(), nameof(model.Title), PollConstants.QuestionTitleMaxLength);

        switch (model.Type)
        {
            case PollQuestionType.SkillRating:
                SkillAttribute = model.SkillAttribute
                                 ?? throw new BusinessException(ExceptionCodes.Poll.SkillAttributeRequired);
                break;
            case PollQuestionType.Award:
                AwardType = model.AwardType ?? MatchAwardType.Custom;
                if (AwardType == MatchAwardType.Custom && Title is null)
                {
                    throw new BusinessException(ExceptionCodes.Poll.CustomAwardTitleRequired);
                }

                break;
            case PollQuestionType.PerformanceRating:
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(model), model.Type, null);
        }
    }
}
