using System;
using System.Collections.Generic;
using System.Linq;
using SquadForge.Constants;
using SquadForge.Enums;
using SquadForge.Etos.Matches;
using SquadForge.Extensions;
using SquadForge.Models.Matches;
using Volo.Abp;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace SquadForge.Entities.Matches;

/// <summary>
/// A fixture between two teams. The home coach creates it and shares the challenge link with the rival coach;
/// once accepted either coach may set the venue and kick-off time. The score only becomes official when
/// both coaches agree on it - just like two captains settling the result after a halı saha game.
/// </summary>
public class Match : FullAuditedAggregateRoot<Guid>, IMultiTenant
{
    public Guid? TenantId { get; private set; }
    public Guid HomeTeamId { get; private set; }
    public Guid? AwayTeamId { get; private set; }
    public MatchFormat Format { get; private set; }
    public MatchStatus Status { get; private set; }

    public string InvitationToken { get; private set; } = default!;
    public DateTime InvitationExpiresAt { get; private set; }

    public DateTime? KickoffAt { get; private set; }
    public int DurationMinutes { get; private set; }
    public string? VenueName { get; private set; }
    public string? VenueAddress { get; private set; }
    public double? VenueLatitude { get; private set; }
    public double? VenueLongitude { get; private set; }
    public string? Notes { get; private set; }

    public Guid? HomeLineupId { get; private set; }
    public Guid? AwayLineupId { get; private set; }

    public int? HomeScore { get; private set; }
    public int? AwayScore { get; private set; }
    public int? ProposedHomeScore { get; private set; }
    public int? ProposedAwayScore { get; private set; }
    public Guid? ResultProposedByTeamId { get; private set; }
    public DateTime? CompletedAt { get; private set; }

    public DateTime? CancelledAt { get; private set; }
    public Guid? CancelledByTeamId { get; private set; }
    public string? CancellationReason { get; private set; }

    private readonly List<MatchParticipant> _participants = new();
    public IReadOnlyCollection<MatchParticipant> Participants => _participants.AsReadOnly();

    public MatchVenue? Venue => VenueName is null
        ? null
        : new MatchVenue(VenueName, VenueAddress, VenueLatitude, VenueLongitude);

    protected Match()
    {
    }

    internal Match(
        Guid id,
        Guid homeTeamId,
        MatchFormat format,
        string invitationToken,
        DateTime invitationExpiresAt,
        Guid? tenantId = null
    ) : base(id)
    {
        TenantId = tenantId;
        HomeTeamId = homeTeamId;
        Format = format;
        Status = MatchStatus.AwaitingOpponent;
        DurationMinutes = MatchConstants.DefaultDurationMinutes;
        SetInvitation(invitationToken, invitationExpiresAt);
    }

    public bool IsParticipant(Guid teamId) => HomeTeamId == teamId || AwayTeamId == teamId;

    public bool IsFinished => Status is MatchStatus.Completed or MatchStatus.Cancelled;

    public MatchSide GetSide(Guid teamId)
    {
        if (teamId == HomeTeamId)
        {
            return MatchSide.Home;
        }

        if (teamId == AwayTeamId)
        {
            return MatchSide.Away;
        }

        throw new BusinessException(ExceptionCodes.Match.NotParticipantMember);
    }

    public Guid? GetOpponentTeamId(Guid teamId) => GetSide(teamId) == MatchSide.Home ? AwayTeamId : HomeTeamId;

    public Guid? GetLineupId(Guid teamId) => GetSide(teamId) == MatchSide.Home ? HomeLineupId : AwayLineupId;

    public IReadOnlyList<MatchParticipant> GetParticipants(Guid teamId) => _participants.Where(p => p.TeamId == teamId).ToList();

    public int? GetGoalsFor(Guid teamId) => GetSide(teamId) == MatchSide.Home ? HomeScore : AwayScore;

    public int? GetGoalsAgainst(Guid teamId) => GetSide(teamId) == MatchSide.Home ? AwayScore : HomeScore;

    public MatchOutcome? GetOutcomeFor(Guid teamId)
    {
        if (Status != MatchStatus.Completed)
        {
            return null;
        }

        var goalsFor = GetGoalsFor(teamId)!.Value;
        var goalsAgainst = GetGoalsAgainst(teamId)!.Value;

        if (goalsFor == goalsAgainst)
        {
            return MatchOutcome.Draw;
        }

        return goalsFor > goalsAgainst ? MatchOutcome.Win : MatchOutcome.Loss;
    }

    public bool IsInvitationUsableAt(DateTime now) => Status == MatchStatus.AwaitingOpponent && now < InvitationExpiresAt;

    internal void AcceptInvitation(Guid awayTeamId, DateTime now)
    {
        EnsureStatus(MatchStatus.AwaitingOpponent);

        if (now >= InvitationExpiresAt)
        {
            throw new BusinessException(ExceptionCodes.Match.InvitationExpired);
        }

        if (awayTeamId == HomeTeamId)
        {
            throw new BusinessException(ExceptionCodes.Match.CannotPlayAgainstItself);
        }

        AwayTeamId = awayTeamId;
        Status = MatchStatus.Scheduled;

        AddDistributedEvent(new MatchScheduledEto
        {
            MatchId = Id,
            HomeTeamId = HomeTeamId,
            AwayTeamId = awayTeamId,
            KickoffAt = KickoffAt
        });
    }

    internal void RenewInvitation(string invitationToken, DateTime invitationExpiresAt)
    {
        EnsureStatus(MatchStatus.AwaitingOpponent);
        SetInvitation(invitationToken, invitationExpiresAt);
    }

    /// <summary>Either coach can set or change when and where the match is played until it kicks off.</summary>
    public void UpdateDetails(
        Guid byTeamId,
        DateTime? kickoffAt,
        int? durationMinutes,
        MatchVenue? venue,
        string? notes,
        DateTime now
    )
    {
        EnsureIsParticipant(byTeamId);
        EnsureStatus(MatchStatus.AwaitingOpponent, MatchStatus.Scheduled);

        SetSchedule(kickoffAt, durationMinutes, now);
        SetVenue(venue);
        Notes = Check.Length(notes.TrimToNull(), nameof(notes), MatchConstants.NotesMaxLength);

        AddUpdatedEvent(byTeamId);
    }

    internal void SubmitTeamSheet(Guid teamId, Guid lineupId, IReadOnlyCollection<MatchParticipantModel> players)
    {
        EnsureIsParticipant(teamId);
        EnsureStatus(MatchStatus.AwaitingOpponent, MatchStatus.Scheduled, MatchStatus.ResultPending);

        if (GetSide(teamId) == MatchSide.Home)
        {
            HomeLineupId = lineupId;
        }
        else
        {
            AwayLineupId = lineupId;
        }

        var memberIds = players.Select(p => p.TeamMemberId).ToHashSet();
        _participants.RemoveAll(p => p.TeamId == teamId && !memberIds.Contains(p.TeamMemberId));

        foreach (var player in players)
        {
            var existing = _participants.FirstOrDefault(p => p.TeamId == teamId && p.TeamMemberId == player.TeamMemberId);
            if (existing is null)
            {
                _participants.Add(new MatchParticipant(Id, teamId, player));
            }
            else
            {
                existing.Update(player);
            }
        }

        AddUpdatedEvent(teamId);
    }

    /// <summary>
    /// A coach reports the final score. If the rival coach already reported exactly the same score the match
    /// is completed right away; a different score replaces the pending one and waits for the other side.
    /// </summary>
    public void ProposeResult(Guid byTeamId, int homeScore, int awayScore, DateTime now)
    {
        EnsureIsParticipant(byTeamId);
        EnsureStatus(MatchStatus.Scheduled, MatchStatus.ResultPending);
        EnsureValidScore(homeScore);
        EnsureValidScore(awayScore);

        if (KickoffAt.HasValue && now < KickoffAt.Value)
        {
            throw new BusinessException(ExceptionCodes.Match.ResultBeforeKickoff);
        }

        var rivalAlreadyAgrees = Status == MatchStatus.ResultPending
                                 && ResultProposedByTeamId != byTeamId
                                 && ProposedHomeScore == homeScore
                                 && ProposedAwayScore == awayScore;
        if (rivalAlreadyAgrees)
        {
            Complete(now);
            return;
        }

        ProposedHomeScore = homeScore;
        ProposedAwayScore = awayScore;
        ResultProposedByTeamId = byTeamId;
        Status = MatchStatus.ResultPending;

        AddDistributedEvent(new MatchResultProposedEto
        {
            MatchId = Id,
            HomeTeamId = HomeTeamId,
            AwayTeamId = AwayTeamId!.Value,
            ProposedByTeamId = byTeamId,
            HomeScore = homeScore,
            AwayScore = awayScore
        });
    }

    public void ConfirmResult(Guid byTeamId, DateTime now)
    {
        EnsureIsParticipant(byTeamId);

        if (Status != MatchStatus.ResultPending)
        {
            throw new BusinessException(ExceptionCodes.Match.NoPendingResult);
        }

        if (ResultProposedByTeamId == byTeamId)
        {
            throw new BusinessException(ExceptionCodes.Match.CannotConfirmOwnResult);
        }

        Complete(now);
    }

    /// <summary>
    /// Either coach can call the match off until a result is reported. While a result is pending only the side
    /// that reported it can cancel (withdrawing its report); the other side has to confirm it or report its own
    /// score, so a reported defeat cannot be made to disappear.
    /// </summary>
    public void Cancel(Guid byTeamId, string? reason, DateTime now)
    {
        EnsureIsParticipant(byTeamId);
        EnsureStatus(MatchStatus.AwaitingOpponent, MatchStatus.Scheduled, MatchStatus.ResultPending);

        if (Status == MatchStatus.ResultPending && ResultProposedByTeamId != byTeamId)
        {
            throw new BusinessException(ExceptionCodes.Match.ResultAwaitingResponse);
        }

        Status = MatchStatus.Cancelled;
        CancelledAt = now;
        CancelledByTeamId = byTeamId;
        CancellationReason = Check.Length(reason.TrimToNull(), nameof(reason), MatchConstants.CancellationReasonMaxLength);
        ClearPendingResult();

        AddDistributedEvent(new MatchCancelledEto
        {
            MatchId = Id,
            HomeTeamId = HomeTeamId,
            AwayTeamId = AwayTeamId,
            CancelledByTeamId = byTeamId,
            Reason = CancellationReason
        });
    }

    internal void InitializeDetails(DateTime? kickoffAt, int? durationMinutes, MatchVenue? venue, string? notes, DateTime now)
    {
        SetSchedule(kickoffAt, durationMinutes, now);
        SetVenue(venue);
        Notes = Check.Length(notes.TrimToNull(), nameof(notes), MatchConstants.NotesMaxLength);
    }

    private void Complete(DateTime now)
    {
        HomeScore = ProposedHomeScore;
        AwayScore = ProposedAwayScore;
        ClearPendingResult();
        Status = MatchStatus.Completed;
        CompletedAt = now;

        AddDistributedEvent(new MatchCompletedEto
        {
            MatchId = Id,
            HomeTeamId = HomeTeamId,
            AwayTeamId = AwayTeamId!.Value,
            HomeScore = HomeScore!.Value,
            AwayScore = AwayScore!.Value
        });
    }

    private void SetSchedule(DateTime? kickoffAt, int? durationMinutes, DateTime now)
    {
        if (kickoffAt.HasValue && kickoffAt != KickoffAt && kickoffAt.Value <= now)
        {
            throw new BusinessException(ExceptionCodes.Match.KickoffInPast);
        }

        var duration = durationMinutes ?? DurationMinutes;
        if (duration is < MatchConstants.MinDurationMinutes or > MatchConstants.MaxDurationMinutes)
        {
            throw new BusinessException(ExceptionCodes.Match.InvalidDuration)
                .WithData("Min", MatchConstants.MinDurationMinutes)
                .WithData("Max", MatchConstants.MaxDurationMinutes);
        }

        KickoffAt = kickoffAt;
        DurationMinutes = duration;
    }

    private void SetVenue(MatchVenue? venue)
    {
        VenueName = venue?.Name;
        VenueAddress = venue?.Address;
        VenueLatitude = venue?.Latitude;
        VenueLongitude = venue?.Longitude;
    }

    private void SetInvitation(string invitationToken, DateTime invitationExpiresAt)
    {
        InvitationToken = Check.NotNullOrWhiteSpace(invitationToken, nameof(invitationToken), MatchConstants.InvitationTokenMaxLength);
        InvitationExpiresAt = invitationExpiresAt;
    }

    private void ClearPendingResult()
    {
        ProposedHomeScore = null;
        ProposedAwayScore = null;
        ResultProposedByTeamId = null;
    }

    private void EnsureIsParticipant(Guid teamId)
    {
        if (!IsParticipant(teamId))
        {
            throw new BusinessException(ExceptionCodes.Match.NotParticipantCoach);
        }
    }

    private void EnsureStatus(params MatchStatus[] allowed)
    {
        if (!allowed.Contains(Status))
        {
            throw new BusinessException(ExceptionCodes.Match.InvalidStatus).WithData("Status", Status);
        }
    }

    private static void EnsureValidScore(int score)
    {
        if (score is < 0 or > MatchConstants.MaxScore)
        {
            throw new BusinessException(ExceptionCodes.Match.InvalidScore).WithData("Max", MatchConstants.MaxScore);
        }
    }

    private void AddUpdatedEvent(Guid byTeamId)
    {
        if (GetDistributedEvents().Any(e => e.EventData is MatchUpdatedEto))
        {
            return;
        }

        AddDistributedEvent(new MatchUpdatedEto
        {
            MatchId = Id,
            HomeTeamId = HomeTeamId,
            AwayTeamId = AwayTeamId,
            UpdatedByTeamId = byTeamId
        });
    }
}
