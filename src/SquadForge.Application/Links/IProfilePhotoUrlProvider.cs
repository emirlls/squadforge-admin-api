using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace SquadForge.Links;

public interface IProfilePhotoUrlProvider
{
    /// <summary>Photo URLs by user id for the users who have a photo; empty while profile photos are switched off.</summary>
    Task<IReadOnlyDictionary<Guid, string>> GetUrlsAsync(IEnumerable<Guid> userIds, CancellationToken cancellationToken = default);
}
