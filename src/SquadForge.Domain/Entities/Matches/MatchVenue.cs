using System.Collections.Generic;
using SquadForge.Constants;
using SquadForge.Extensions;
using Volo.Abp;
using Volo.Abp.Domain.Values;

namespace SquadForge.Entities.Matches;

/// <summary>Where the match is played: the halı saha name, an optional address and map coordinates.</summary>
public class MatchVenue : ValueObject
{
    public string Name { get; }
    public string? Address { get; }
    public double? Latitude { get; }
    public double? Longitude { get; }

    public MatchVenue(string name, string? address = null, double? latitude = null, double? longitude = null)
    {
        Name = Check.NotNullOrWhiteSpace(name, nameof(name), MatchConstants.VenueNameMaxLength).Trim();
        Address = Check.Length(address.TrimToNull(), nameof(address), MatchConstants.VenueAddressMaxLength);

        if (latitude.HasValue != longitude.HasValue
            || latitude is < -90 or > 90
            || longitude is < -180 or > 180)
        {
            throw new BusinessException(ExceptionCodes.Match.InvalidCoordinates);
        }

        Latitude = latitude;
        Longitude = longitude;
    }

    protected override IEnumerable<object> GetAtomicValues()
    {
        yield return Name;
        yield return Address ?? string.Empty;
        yield return Latitude ?? double.NaN;
        yield return Longitude ?? double.NaN;
    }
}
