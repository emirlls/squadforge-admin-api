namespace SquadForge.Captcha;

public static class CaptchaConstants
{
    /// <summary>Request header carrying the Turnstile token of the form that was just submitted.</summary>
    public const string HeaderName = "X-Captcha-Token";

    /// <summary>Public Turnstile site key for the web client; empty while the check is off.</summary>
    public const string SiteKeySetting = "SquadForge.Captcha.TurnstileSiteKey";

    /// <summary>
    /// The form a token was solved on (Turnstile's "action"), so a token from one form cannot be spent on another.
    /// </summary>
    public static class Actions
    {
        public const string Register = "register";
        public const string EmailConfirmation = "email-confirmation";
        public const string PasswordReset = "password-reset";
    }
}
