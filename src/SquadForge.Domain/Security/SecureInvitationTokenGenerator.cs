using System.Buffers.Text;
using System.Security.Cryptography;
using Volo.Abp.DependencyInjection;

namespace SquadForge.Security;

public class SecureInvitationTokenGenerator : IInvitationTokenGenerator, ISingletonDependency
{
    /// <summary>192 bits of entropy, encoded as 32 base64url characters.</summary>
    private const int TokenByteLength = 24;

    public string Generate()
    {
        return Base64Url.EncodeToString(RandomNumberGenerator.GetBytes(TokenByteLength));
    }
}
