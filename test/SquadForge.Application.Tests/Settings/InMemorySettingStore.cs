using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Volo.Abp.Settings;

namespace SquadForge.Settings;

/// <summary>
/// Global setting values for tests. The module only reads settings; in the real app the host's setting management
/// stores them.
/// </summary>
public class InMemorySettingStore : ISettingStore
{
    private readonly ConcurrentDictionary<string, string?> _globalValues = new();

    public void SetGlobal(string name, string? value) => _globalValues[name] = value;

    public Task<string?> GetOrNullAsync(string name, string? providerName, string? providerKey)
    {
        return Task.FromResult(providerName == GlobalSettingValueProvider.ProviderName
            ? _globalValues.GetValueOrDefault(name)
            : null);
    }

    public async Task<List<SettingValue>> GetAllAsync(string[] names, string? providerName, string? providerKey)
    {
        var values = new List<SettingValue>();
        foreach (var name in names.Distinct())
        {
            values.Add(new SettingValue(name, await GetOrNullAsync(name, providerName, providerKey)));
        }

        return values;
    }
}
