using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Shouldly;
using SquadForge.Constants;
using Volo.Abp;
using Xunit;

namespace SquadForge.Captcha;

public class TurnstileCaptchaVerifierTests
{
    private const string Secret = "secret-key";
    private const string Token = "solved-token";

    private readonly FakeCloudflare _cloudflare = new();

    private TurnstileCaptchaVerifier CreateVerifier(string? token = Token, string? secret = Secret, bool validateAction = true)
    {
        var httpContext = new DefaultHttpContext();
        httpContext.Connection.RemoteIpAddress = IPAddress.Parse("203.0.113.7");
        if (token is not null)
        {
            httpContext.Request.Headers[CaptchaConstants.HeaderName] = token;
        }

        return new TurnstileCaptchaVerifier(
            new FakeHttpClientFactory(_cloudflare),
            new HttpContextAccessor { HttpContext = httpContext },
            Options.Create(new TurnstileOptions { SecretKey = secret, ValidateAction = validateAction }),
            NullLogger<TurnstileCaptchaVerifier>.Instance);
    }

    private static async Task ShouldFailWithAsync(Task check, string code)
    {
        (await Should.ThrowAsync<BusinessException>(check)).Code.ShouldBe(code);
    }

    [Fact]
    public async Task A_token_solved_on_the_same_form_passes_and_cloudflare_gets_the_visitor_ip()
    {
        _cloudflare.Respond("""{"success": true, "action": "register"}""");

        await CreateVerifier().EnsureHumanAsync(CaptchaConstants.Actions.Register);

        _cloudflare.Form.ShouldBe("secret=secret-key&response=solved-token&remoteip=203.0.113.7");
    }

    [Fact]
    public async Task Without_a_secret_key_the_check_is_off()
    {
        await CreateVerifier(token: null, secret: null).EnsureHumanAsync(CaptchaConstants.Actions.Register);

        _cloudflare.Form.ShouldBeNull();
    }

    [Fact]
    public async Task A_request_without_a_token_is_refused_without_asking_cloudflare()
    {
        await ShouldFailWithAsync(CreateVerifier(token: null).EnsureHumanAsync(CaptchaConstants.Actions.Register), ExceptionCodes.Captcha.Failed);

        _cloudflare.Form.ShouldBeNull();
    }

    [Fact]
    public async Task A_token_cloudflare_rejects_is_refused()
    {
        _cloudflare.Respond("""{"success": false, "error-codes": ["timeout-or-duplicate"]}""");

        await ShouldFailWithAsync(CreateVerifier().EnsureHumanAsync(CaptchaConstants.Actions.PasswordReset), ExceptionCodes.Captcha.Failed);
    }

    [Fact]
    public async Task A_token_from_another_form_is_refused()
    {
        _cloudflare.Respond("""{"success": true, "action": "register"}""");

        await ShouldFailWithAsync(CreateVerifier().EnsureHumanAsync(CaptchaConstants.Actions.PasswordReset), ExceptionCodes.Captcha.Failed);
    }

    [Fact]
    public async Task The_action_check_can_be_turned_off_for_cloudflare_test_keys()
    {
        _cloudflare.Respond("""{"success": true, "action": "test"}""");

        await CreateVerifier(validateAction: false).EnsureHumanAsync(CaptchaConstants.Actions.EmailConfirmation);
    }

    [Fact]
    public async Task When_cloudflare_cannot_be_reached_the_request_is_refused()
    {
        _cloudflare.Respond("upstream error", HttpStatusCode.BadGateway);

        await ShouldFailWithAsync(CreateVerifier().EnsureHumanAsync(CaptchaConstants.Actions.Register), ExceptionCodes.Captcha.Unavailable);
    }

    [Fact]
    public async Task An_oversized_token_is_refused_without_asking_cloudflare()
    {
        await ShouldFailWithAsync(
            CreateVerifier(token: new string('x', 2049)).EnsureHumanAsync(CaptchaConstants.Actions.Register),
            ExceptionCodes.Captcha.Failed);

        _cloudflare.Form.ShouldBeNull();
    }

    /// <summary>Answers siteverify with a canned response and remembers the form it was sent.</summary>
    private sealed class FakeCloudflare : HttpMessageHandler
    {
        private string _body = "{}";
        private HttpStatusCode _status = HttpStatusCode.OK;

        public string? Form { get; private set; }

        public void Respond(string body, HttpStatusCode status = HttpStatusCode.OK)
        {
            _body = body;
            _status = status;
        }

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            Form = await request.Content!.ReadAsStringAsync(cancellationToken);
            return new HttpResponseMessage(_status) { Content = new StringContent(_body, Encoding.UTF8, "application/json") };
        }
    }

    private sealed class FakeHttpClientFactory(HttpMessageHandler handler) : IHttpClientFactory
    {
        public HttpClient CreateClient(string name) => new(handler, disposeHandler: false);
    }
}
