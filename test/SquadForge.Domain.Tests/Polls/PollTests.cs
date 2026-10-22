using System;
using System.Linq;
using Shouldly;
using SquadForge.Constants;
using SquadForge.Entities.Polls;
using SquadForge.Enums;
using SquadForge.Etos.Polls;
using SquadForge.Models.Polls;
using Volo.Abp.Guids;
using Xunit;

namespace SquadForge.Polls;

public class PollTests
{
    private static readonly Guid Voter = Guid.NewGuid();
    private static readonly Guid Candidate1 = Guid.NewGuid();
    private static readonly Guid Candidate2 = Guid.NewGuid();
    private static readonly Guid Newcomer = Guid.NewGuid();

    private static Poll CreateMatchReview(bool restrictToCandidates = false)
    {
        var model = new PollCreateModel(
            "Maç sonu",
            null,
            TestData.Now.AddDays(1),
            [Candidate1, Candidate2],
            [
                new PollQuestionModel(PollQuestionType.Award, null, null, MatchAwardType.ManOfTheMatch),
                new PollQuestionModel(PollQuestionType.PerformanceRating, null, null, null)
            ],
            restrictToCandidates);

        return new Poll(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), PollPurpose.MatchReview, model, SimpleGuidGenerator.Instance);
    }

    private static PollQuestion Award(Poll poll) => poll.Questions.Single(q => q.Type == PollQuestionType.Award);

    private static PollQuestion Rating(Poll poll) => poll.Questions.Single(q => q.Type == PollQuestionType.PerformanceRating);

    [Fact]
    public void A_valid_ballot_passes()
    {
        var poll = CreateMatchReview();

        poll.ValidateBallot(Voter,
        [
            new PollAnswerModel(Award(poll).Id, Candidate1, null),
            new PollAnswerModel(Rating(poll).Id, Candidate1, 8),
            new PollAnswerModel(Rating(poll).Id, Candidate2, 6)
        ]);
    }

    [Fact]
    public void Nobody_can_vote_for_themselves()
    {
        var poll = CreateMatchReview();

        Action vote = () => poll.ValidateBallot(Candidate1, [new PollAnswerModel(Award(poll).Id, Candidate1, null)]);

        vote.ShouldFailWith(ExceptionCodes.Poll.SelfVoteNotAllowed);
    }

    [Fact]
    public void An_award_takes_a_single_pick()
    {
        var poll = CreateMatchReview();

        Action vote = () => poll.ValidateBallot(Voter,
        [
            new PollAnswerModel(Award(poll).Id, Candidate1, null),
            new PollAnswerModel(Award(poll).Id, Candidate2, null)
        ]);

        vote.ShouldFailWith(ExceptionCodes.Poll.AwardAllowsSingleChoice);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(11)]
    public void Ratings_must_be_between_one_and_ten(int score)
    {
        var poll = CreateMatchReview();

        Action vote = () => poll.ValidateBallot(Voter, [new PollAnswerModel(Rating(poll).Id, Candidate1, score)]);

        vote.ShouldFailWith(ExceptionCodes.Poll.ScoreOutOfRange);
    }

    [Fact]
    public void Only_candidates_vote_when_the_poll_is_restricted()
    {
        var poll = CreateMatchReview(restrictToCandidates: true);

        Action vote = () => poll.ValidateBallot(Voter, [new PollAnswerModel(Award(poll).Id, Candidate1, null)]);

        vote.ShouldFailWith(ExceptionCodes.Poll.VoterNotAllowed);
    }

    [Fact]
    public void Skill_assessments_only_take_skill_questions()
    {
        var model = new PollCreateModel(
            "Yetenekler",
            null,
            TestData.Now.AddDays(1),
            [Candidate1],
            [new PollQuestionModel(PollQuestionType.Award, null, null, MatchAwardType.Fastest)],
            false);

        Action create = () => _ = new Poll(Guid.NewGuid(), Guid.NewGuid(), null, PollPurpose.SkillAssessment, model, SimpleGuidGenerator.Instance);

        create.ShouldFailWith(ExceptionCodes.Poll.QuestionTypeNotAllowed);
    }

    [Fact]
    public void Voting_stops_at_the_deadline()
    {
        var poll = CreateMatchReview();

        Action vote = () => poll.EnsureAcceptsVotesAt(poll.ClosesAt);

        vote.ShouldFailWith(ExceptionCodes.Poll.VotingPeriodEnded);
    }

    [Fact]
    public void A_closed_poll_cannot_be_closed_again()
    {
        var poll = CreateMatchReview();
        poll.Close(TestData.Now, []);

        Action close = () => poll.Close(TestData.Now, []);

        close.ShouldFailWith(ExceptionCodes.Poll.NotOpen);
        poll.Status.ShouldBe(PollStatus.Closed);
    }

    [Fact]
    public void A_member_who_joined_later_can_be_added_and_voted_for()
    {
        var poll = CreateMatchReview();

        var added = poll.AddCandidates([Newcomer, Candidate1], TestData.Now);

        added.ShouldBe([Newcomer]);
        poll.IsCandidate(Newcomer).ShouldBeTrue();
        poll.GetDistributedEvents().Select(e => e.EventData).OfType<PollCandidatesAddedEto>().ShouldHaveSingleItem()
            .CandidateMemberIds.ShouldBe([Newcomer]);
        poll.ValidateBallot(Voter, [new PollAnswerModel(Rating(poll).Id, Newcomer, 7)]);
    }

    [Fact]
    public void Adding_members_who_are_already_candidates_changes_nothing()
    {
        var poll = CreateMatchReview();

        var added = poll.AddCandidates([Candidate1, Candidate2], TestData.Now);

        added.ShouldBeEmpty();
        poll.Candidates.Count.ShouldBe(2);
        poll.GetDistributedEvents().Select(e => e.EventData).OfType<PollCandidatesAddedEto>().ShouldBeEmpty();
    }

    [Fact]
    public void An_added_candidate_may_vote_when_voting_is_restricted_to_candidates()
    {
        var poll = CreateMatchReview(restrictToCandidates: true);

        poll.AddCandidates([Newcomer], TestData.Now);

        poll.ValidateBallot(Newcomer, [new PollAnswerModel(Rating(poll).Id, Candidate1, 6)]);
    }

    [Fact]
    public void Candidates_cannot_be_added_once_voting_is_over()
    {
        var poll = CreateMatchReview();

        Action afterDeadline = () => poll.AddCandidates([Newcomer], poll.ClosesAt);
        afterDeadline.ShouldFailWith(ExceptionCodes.Poll.VotingPeriodEnded);

        poll.Close(TestData.Now, []);
        Action afterClose = () => poll.AddCandidates([Newcomer], TestData.Now);
        afterClose.ShouldFailWith(ExceptionCodes.Poll.NotOpen);
        poll.IsCandidate(Newcomer).ShouldBeFalse();
    }
}
