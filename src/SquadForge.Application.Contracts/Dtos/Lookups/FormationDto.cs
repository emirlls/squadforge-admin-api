using System.Collections.Generic;
using SquadForge.Enums;

namespace SquadForge.Dtos.Lookups;

public record FormationDto(string Code, string Shape, MatchFormat Format, IReadOnlyList<FormationSlotDto> Slots);

public record FormationSlotDto(int Index, PlayerPosition Position, string PositionCode, double X, double Y);
