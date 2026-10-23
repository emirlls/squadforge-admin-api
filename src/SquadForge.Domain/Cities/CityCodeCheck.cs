using SquadForge.Constants;
using Volo.Abp;

namespace SquadForge.Cities;

internal static class CityCodeCheck
{
    /// <returns>The code itself, so it can be assigned in one go.</returns>
    public static int? EnsureKnown(int? cityCode)
    {
        if (cityCode.HasValue && !CityCatalog.Exists(cityCode.Value))
        {
            throw new BusinessException(ExceptionCodes.City.Unknown).WithData("Code", cityCode.Value);
        }

        return cityCode;
    }
}
