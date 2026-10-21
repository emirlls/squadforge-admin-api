using System;
using Microsoft.Extensions.Localization;
using Volo.Abp.DependencyInjection;

namespace SquadForge.Localization;

/// <summary>Resolves <c>Enum:{Type}.{Member}</c> keys of the SquadForge resource.</summary>
public class SquadForgeEnumLocalizer : ITransientDependency
{
    private readonly IStringLocalizer<SquadForgeResource> _localizer;

    public SquadForgeEnumLocalizer(IStringLocalizer<SquadForgeResource> localizer)
    {
        _localizer = localizer;
    }

    public string Localize<TEnum>(TEnum value) where TEnum : struct, Enum
    {
        return _localizer[$"Enum:{typeof(TEnum).Name}.{value}"];
    }

    public string Localize(string key) => _localizer[key];
}
