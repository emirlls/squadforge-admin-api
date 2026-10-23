namespace SquadForge.Dtos.AttendancePolls;

/// <param name="NoAnswer">Asked members who have not answered yet.</param>
public record AttendanceCountsDto(int Yes, int No, int Maybe, int NoAnswer);
