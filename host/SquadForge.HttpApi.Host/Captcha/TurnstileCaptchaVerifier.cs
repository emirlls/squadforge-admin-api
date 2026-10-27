using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using SquadForge.Constants;
using Volo.Abp;
using Volo.Abp.DependencyInjection;

namespace SquadForge.Captcha;

/// <summary>
/// Asks Cloudflare whether the Turnstile token sent with the request is genuine, unused and solved on the expected
/// form. Fails closed: when Cloudflare cannot be reached the request is refused, since letting it through is exactly
/// what a bot would wait for.
/// </summary>
public class TurnstileCaptchaVerifier : ICaptchaVerifier, ITransientDependency
{
    public const string HttpClientName = "Turnstile";

    /// <summary>Turnstile tokens are at most 2048 characters.</summary>
    private const int MaxTokenLength = 2048;

    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly TurnstileOptions _options;
    private readonly ILogger<TurnstileCaptchaVerifier> _logger;

    public TurnstileCaptchaVerifier(
        IHttpClientFactory httpClientFactory,
        IHttpContextAccessor httpContextAccessor,
        IOptions<TurnstileOptions> options,
        ILogger<TurnstileCaptchaVerifier> logger)
    {
        _httpClientFactory = httpClientFactory;
        _httpContextAccessor = httpContextAccessor;
        _options = options.Value;
        _logger = logger;
    }

    public async Task EnsureHumanAsync(string action, CancellationToken cancellationToken = default)
    {
        if (!_options.IsEnabled)
        {
            return;
        }

        var httpContext = _httpContextAccessor.HttpContext;
        var token = httpContext?.Request.Headers[CaptchaConstants.HeaderName].ToString();
        if (string.IsNullOrWhiteSpace(token) || token.Length > MaxTokenLength)
        {
            throw new BusinessException(ExceptionCodes.Captcha.Failed);
        }

        var result = await VerifyAsync(token, httpContext?.Connection.RemoteIpAddress?.ToString(), cancellationToken);
        if (!result.Success || (_options.ValidateAction && !string.Equals(result.Action, action, StringComparison.Ordinal)))
        {
            _logger.LogInformation(
                "Turnstile refused a {Action} request (action {TokenAction}, errors {Errors}).",
                action,
                result.Action,
                string.Join(",", result.ErrorCodes ?? []));
            throw new BusinessException(ExceptionCodes.Captcha.Failed);
        }
    }

    private async Task<SiteVerifyResult> VerifyAsync(string token, string? remoteIp, CancellationToken cancellationToken)
    {
        var form = new Dictionary<string, string> { ["secret"] = _options.SecretKey!, ["response"] = token };
        if (remoteIp is not null)
        {
            form["remoteip"] = remoteIp;
        }

        try
        {
            using var response = await _httpClientFactory.CreateClient(HttpClientName)
                .PostAsync(_options.VerifyUrl, new FormUrlEncodedContent(form), cancellationToken);
            response.EnsureSuccessStatusCode();

            return await response.Content.ReadFromJsonAsync<SiteVerifyResult>(cancellationToken)
                   ?? throw new JsonException("Empty siteverify response.");
        }
        catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException or JsonException)
        {
            _logger.LogWarning(exception, "Turnstile could not be reached; the request is refused.");
            throw new BusinessException(ExceptionCodes.Captcha.Unavailable);
        }
    }

    private sealed record SiteVerifyResult(
        [property: JsonPropertyName("success")] bool Success,
        [property: JsonPropertyName("action")] string? Action,
        [property: JsonPropertyName("error-codes")] string[]? ErrorCodes);
}
