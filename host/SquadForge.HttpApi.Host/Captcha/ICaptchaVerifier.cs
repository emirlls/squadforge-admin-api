using System.Threading;
using System.Threading.Tasks;

namespace SquadForge.Captcha;

/// <summary>Tells people from bots on the forms anyone can submit without signing in.</summary>
public interface ICaptchaVerifier
{
    /// <summary>
    /// Checks the token of the current request (<see cref="CaptchaConstants.HeaderName"/>) for the given form and
    /// throws a business exception when it is missing or refused.
    /// </summary>
    /// <param name="action">One of <see cref="CaptchaConstants.Actions"/>.</param>
    Task EnsureHumanAsync(string action, CancellationToken cancellationToken = default);
}
