namespace SquadForge.Captcha;

/// <summary>Cloudflare Turnstile (Captcha:Turnstile section).</summary>
public class TurnstileOptions
{
    /// <summary>The widget's secret key. Without it the check is off, as in local development.</summary>
    public string? SecretKey { get; set; }

    public string VerifyUrl { get; set; } = "https://challenges.cloudflare.com/turnstile/v0/siteverify";

    /// <summary>
    /// Whether the token must come from the expected form. Cloudflare's test keys answer with the action "test",
    /// so local tests with them turn this off.
    /// </summary>
    public bool ValidateAction { get; set; } = true;

    public bool IsEnabled => !string.IsNullOrWhiteSpace(SecretKey);
}
