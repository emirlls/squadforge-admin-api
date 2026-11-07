using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Medallion.Threading;
using Medallion.Threading.Redis;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Extensions.DependencyInjection;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;
using Microsoft.OpenApi;
using OpenIddict.Server.AspNetCore;
using OpenIddict.Validation.AspNetCore;
using SquadForge.Account;
using SquadForge.Captcha;
using SquadForge.Emailing;
using SquadForge.EntityFrameworkCore;
using SquadForge.HealthChecks;
using SquadForge.LinkPreviews;
using SquadForge.MultiTenancy;
using StackExchange.Redis;
using Volo.Abp;
using Volo.Abp.Account;
using Volo.Abp.Application.Dtos;
using Volo.Abp.AspNetCore.Auditing;
using Volo.Abp.AspNetCore.Serilog;
using Volo.Abp.Autofac;
using Volo.Abp.BackgroundWorkers;
using Volo.Abp.BlobStoring;
using Volo.Abp.BlobStoring.FileSystem;
using Volo.Abp.BlobStoring.Minio;
using Volo.Abp.Caching;
using Volo.Abp.Caching.StackExchangeRedis;
using Volo.Abp.DistributedLocking;
using Volo.Abp.Emailing;
using Volo.Abp.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore.DistributedEvents;
using Volo.Abp.EntityFrameworkCore.PostgreSql;
using Volo.Abp.EventBus.Distributed;
using Volo.Abp.EventBus.RabbitMq;
using Volo.Abp.Identity;
using Volo.Abp.Identity.AspNetCore;
using Volo.Abp.VirtualFileSystem;
using Volo.Abp.Identity.EntityFrameworkCore;
using Volo.Abp.Localization;
using Volo.Abp.Modularity;
using Volo.Abp.MultiTenancy;
using Volo.Abp.OpenIddict;
using Volo.Abp.OpenIddict.EntityFrameworkCore;
using Volo.Abp.PermissionManagement;
using Volo.Abp.PermissionManagement.EntityFrameworkCore;
using Volo.Abp.PermissionManagement.HttpApi;
using Volo.Abp.PermissionManagement.Identity;
using Volo.Abp.PermissionManagement.OpenIddict;
using Volo.Abp.SettingManagement.EntityFrameworkCore;
using Volo.Abp.Swashbuckle;
using Volo.Abp.Timing;
using Volo.Abp.UI.Navigation.Urls;

namespace SquadForge;

[DependsOn(
    typeof(SquadForgeApplicationModule),
    typeof(SquadForgeEntityFrameworkCoreModule),
    typeof(SquadForgeHttpApiModule),
    typeof(AbpAutofacModule),
    typeof(AbpAspNetCoreSerilogModule),
    typeof(AbpSwashbuckleModule),
    typeof(AbpEntityFrameworkCorePostgreSqlModule),
    // Infrastructure: Redis (cache + distributed lock), RabbitMQ (distributed events), MinIO or a directory (blobs)
    typeof(AbpCachingStackExchangeRedisModule),
    typeof(AbpDistributedLockingModule),
    typeof(AbpEventBusRabbitMqModule),
    typeof(AbpBlobStoringMinioModule),
    typeof(AbpBlobStoringFileSystemModule),
    // Users, registration and token issuing. The SquadForge module itself only relies on ICurrentUser.
    typeof(AbpAccountApplicationModule),
    typeof(AbpAccountHttpApiModule),
    typeof(AbpIdentityAspNetCoreModule),
    typeof(AbpIdentityEntityFrameworkCoreModule),
    typeof(AbpOpenIddictAspNetCoreModule),
    typeof(AbpOpenIddictEntityFrameworkCoreModule),
    // Platform administration: users, roles (/api/identity/*) and permission grants (/api/permission-management/*),
    // protected by the AbpIdentity.* permissions that only the admin role holds.
    typeof(AbpIdentityApplicationModule),
    typeof(AbpIdentityHttpApiModule),
    typeof(AbpPermissionManagementApplicationModule),
    typeof(AbpPermissionManagementHttpApiModule),
    typeof(AbpPermissionManagementDomainIdentityModule),
    typeof(AbpPermissionManagementDomainOpenIddictModule),
    typeof(AbpPermissionManagementEntityFrameworkCoreModule),
    typeof(AbpSettingManagementEntityFrameworkCoreModule)
)]
public class SquadForgeHttpApiHostModule : AbpModule
{
    private const string ApplicationName = "SquadForge";

    public override void PreConfigureServices(ServiceConfigurationContext context)
    {
        var configuration = context.Services.GetConfiguration();

        PreConfigure<OpenIddictBuilder>(builder =>
        {
            builder.AddValidation(options =>
            {
                options.AddAudiences(AuthConstants.Audience);
                options.UseLocalServer();
                options.UseAspNetCore();
            });
        });

        PreConfigure<OpenIddictServerBuilder>(builder =>
        {
            builder.SetAccessTokenLifetime(TimeSpan.FromHours(1));
            // Refresh tokens live in the browser's localStorage; a short window limits what a stolen one is worth.
            builder.SetRefreshTokenLifetime(TimeSpan.FromDays(14));

            // Behind the reverse proxy the request URL is not the public one; issue tokens for the public address.
            var authority = configuration["AuthServer:Authority"];
            if (!string.IsNullOrWhiteSpace(authority))
            {
                builder.SetIssuer(new Uri(authority));
            }
        });

        if (!configuration.GetValue("AuthServer:UseDevelopmentCertificate", true))
        {
            PreConfigure<AbpOpenIddictAspNetCoreOptions>(options =>
            {
                options.AddDevelopmentEncryptionAndSigningCertificate = false;
            });

            PreConfigure<OpenIddictServerBuilder>(builder =>
            {
                builder.AddProductionEncryptionAndSigningCertificate(
                    configuration["AuthServer:CertificatePath"]!,
                    configuration["AuthServer:CertificatePassPhrase"]!);
            });
        }
    }

    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        var configuration = context.Services.GetConfiguration();

        Configure<AbpClockOptions>(options => options.Kind = DateTimeKind.Utc);
        Configure<AbpMultiTenancyOptions>(options => options.IsEnabled = MultiTenancyConsts.IsEnabled);
        Configure<AbpLocalizationOptions>(options =>
        {
            options.Languages.Add(new LanguageInfo("en", "en", "English"));
            options.Languages.Add(new LanguageInfo("tr", "tr", "Türkçe"));
        });

        // No list endpoint needs more than a page of 100; larger requests are rejected instead of loading thousands of rows.
        LimitedResultRequestDto.MaxMaxResultCount = 100;

        ConfigureDatabase(context);
        ConfigureEventBoxes();
        ConfigureAuthentication(context, configuration);
        ConfigureForwardedHeaders(context, configuration);
        ConfigureRedis(context, configuration);
        ConfigureBlobStoring(configuration);
        ConfigureSwagger(context);
        ConfigureCors(context, configuration);
        ConfigureAuditing();
        ConfigureEmailing(context, configuration);
        ConfigureAbuseProtection(context, configuration);
        ConfigureHealthChecks(context);
    }

    private static void ConfigureDatabase(ServiceConfigurationContext context)
    {
        context.Services.AddAbpDbContext<SquadForgeHttpApiHostDbContext>(options =>
        {
            options.AddDefaultRepositories(includeAllEntities: true);
        });

        context.Services.Configure<AbpDbContextOptions>(options => options.UseNpgsql());
    }

    /// <summary>
    /// Transactional outbox and inbox: events are written in the same database transaction as the change
    /// that raised them and relayed to RabbitMQ by a background sender, so a crash after the commit no longer
    /// loses notifications, cache invalidations or lineup clean-ups. Incoming events are stored first and
    /// handled exactly once. Both processors take the Redis distributed lock, so only one instance runs them.
    /// </summary>
    private void ConfigureEventBoxes()
    {
        Configure<AbpDistributedEventBusOptions>(options =>
        {
            options.Outboxes.Configure(config => config.UseDbContext<SquadForgeHttpApiHostDbContext>());
            options.Inboxes.Configure(config => config.UseDbContext<SquadForgeHttpApiHostDbContext>());
        });
    }

    private static void ConfigureAuthentication(ServiceConfigurationContext context, IConfiguration configuration)
    {
        context.Services.ForwardIdentityAuthenticationForBearer(OpenIddictValidationAspNetCoreDefaults.AuthenticationScheme);

        if (!configuration.GetValue<bool>("AuthServer:RequireHttpsMetadata"))
        {
            context.Services.Configure<OpenIddictServerAspNetCoreOptions>(options =>
            {
                options.DisableTransportSecurityRequirement = true;
            });
        }
    }

    /// <summary>
    /// In production TLS ends at the reverse proxy, which talks to the API over plain HTTP. Reading
    /// X-Forwarded-Proto/For lets the API see the original HTTPS request (OpenIddict refuses plain HTTP when
    /// RequireHttpsMetadata is on) and the real client address. The API port is published only to the host's
    /// loopback interface, so the proxy is the only possible sender; it arrives through the Docker bridge,
    /// whose address is not known in advance, hence no proxy allow-list.
    /// </summary>
    private static void ConfigureForwardedHeaders(ServiceConfigurationContext context, IConfiguration configuration)
    {
        if (!configuration.GetValue<bool>("App:BehindReverseProxy"))
        {
            return;
        }

        context.Services.Configure<ForwardedHeadersOptions>(options =>
        {
            options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
            options.KnownIPNetworks.Clear();
            options.KnownProxies.Clear();
        });
    }

    /// <summary>
    /// One Redis connection serves the distributed cache (ABP reads Redis:Configuration itself),
    /// the distributed lock, the SignalR backplane and the shared data-protection key ring.
    /// </summary>
    private static void ConfigureRedis(ServiceConfigurationContext context, IConfiguration configuration)
    {
        context.Services.Configure<AbpDistributedCacheOptions>(options => options.KeyPrefix = ApplicationName + ":");

        var redisOptions = ConfigurationOptions.Parse(configuration["Redis:Configuration"]!);
        redisOptions.AbortOnConnectFail = false;
        var redis = ConnectionMultiplexer.Connect(redisOptions);

        context.Services.AddSingleton<IConnectionMultiplexer>(redis);
        context.Services.AddSingleton<IDistributedLockProvider>(_ => new RedisDistributedSynchronizationProvider(redis.GetDatabase()));

        context.Services
            .AddSignalR()
            .AddStackExchangeRedis(options =>
            {
                options.ConnectionFactory = _ => Task.FromResult<IConnectionMultiplexer>(redis);
                options.Configuration.ChannelPrefix = RedisChannel.Literal(ApplicationName);
            });

        context.Services
            .AddDataProtection()
            .SetApplicationName(ApplicationName)
            .PersistKeysToStackExchangeRedis(redis, $"{ApplicationName}:DataProtection-Keys");
    }

    /// <summary>
    /// Team logos and profile photos. A single server keeps them in a mounted directory (BlobStoring:Provider = FileSystem);
    /// MinIO serves local development and setups with more than one API instance.
    /// </summary>
    private void ConfigureBlobStoring(IConfiguration configuration)
    {
        Configure<AbpBlobStoringOptions>(options =>
        {
            options.Containers.ConfigureDefault(container =>
            {
                if (string.Equals(configuration["BlobStoring:Provider"], "FileSystem", StringComparison.OrdinalIgnoreCase))
                {
                    container.UseFileSystem(fileSystem => fileSystem.BasePath = configuration["BlobStoring:FileSystemPath"]!);
                    return;
                }

                container.UseMinio(minio =>
                {
                    minio.EndPoint = configuration["Minio:EndPoint"]!;
                    minio.AccessKey = configuration["Minio:AccessKey"]!;
                    minio.SecretKey = configuration["Minio:SecretKey"]!;
                    minio.WithSSL = configuration.GetValue<bool>("Minio:WithSSL");
                    minio.CreateBucketIfNotExists = true;
                });
            });
        });
    }

    private static void ConfigureSwagger(ServiceConfigurationContext context)
    {
        const string securitySchemeName = "oauth2";

        context.Services.AddAbpSwaggerGen(options =>
        {
            options.SwaggerDoc("v1", new OpenApiInfo { Title = "SquadForge API", Version = "v1" });
            options.DocInclusionPredicate((_, description) => !description.RelativePath!.StartsWith("api/abp/"));
            options.CustomSchemaIds(type => type.FullName);

            options.AddSecurityDefinition(securitySchemeName, new OpenApiSecurityScheme
            {
                Type = SecuritySchemeType.OAuth2,
                Description = "Log in with your user name / e-mail and password.",
                Flows = new OpenApiOAuthFlows
                {
                    Password = new OpenApiOAuthFlow
                    {
                        TokenUrl = new Uri("/connect/token", UriKind.Relative),
                        Scopes = new Dictionary<string, string> { [AuthConstants.Scope] = "SquadForge API" }
                    }
                }
            });
            options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
            {
                { new OpenApiSecuritySchemeReference(securitySchemeName, document), [AuthConstants.Scope] }
            });

            foreach (var xmlFile in Directory.GetFiles(AppContext.BaseDirectory, "SquadForge.*.xml"))
            {
                options.IncludeXmlComments(xmlFile, includeControllerXmlComments: true);
            }
        });
    }

    /// <summary>
    /// Exact origins only. The client authenticates with a bearer header (SignalR too, with withCredentials off),
    /// so cookies never need to cross origins and credentials stay disallowed.
    /// </summary>
    private static void ConfigureCors(ServiceConfigurationContext context, IConfiguration configuration)
    {
        context.Services.AddCors(options =>
        {
            options.AddDefaultPolicy(builder =>
            {
                builder
                    .WithOrigins(
                        configuration["App:CorsOrigins"]?
                            .Split(",", StringSplitOptions.RemoveEmptyEntries)
                            .Select(origin => origin.Trim().RemovePostFix("/"))
                            .ToArray() ?? [])
                    .WithAbpExposedHeaders()
                    .AllowAnyHeader()
                    .AllowAnyMethod();
            });
        });
    }

    /// <summary>
    /// Invitation links (and their link previews) carry their secret token in the URL path, and the password-reset and
    /// e-mail confirmation requests carry theirs in the body. Audit entries are written to the log (there is no audit
    /// store), so these requests are left out rather than copying working links into log files.
    /// </summary>
    private void ConfigureAuditing()
    {
        Configure<AbpAspNetCoreAuditingOptions>(options =>
        {
            options.IgnoredUrls.Add($"/{SquadForgeRemoteServiceConsts.RoutePrefix}/team-invitations");
            options.IgnoredUrls.Add($"/{SquadForgeRemoteServiceConsts.RoutePrefix}/matches/invitations");
            options.IgnoredUrls.Add("/api/account/verify-password-reset-token");
            options.IgnoredUrls.Add("/api/account/reset-password");
            options.IgnoredUrls.Add("/api/account/confirm-email");
            options.IgnoredUrls.Add($"/{LinkPreviewController.RoutePrefix}");
        });
    }

    /// <summary>
    /// Password-reset mails link to the web client and use the templates in Emailing/Templates. SMTP itself is
    /// configured through the Abp.Mailing.* settings (Settings section / Settings__ environment variables);
    /// debug builds log mails instead of sending them.
    /// </summary>
    private void ConfigureEmailing(ServiceConfigurationContext context, IConfiguration configuration)
    {
        Configure<AppUrlOptions>(options =>
        {
            var app = options.Applications[ApplicationName];
            app.RootUrl = configuration["SquadForge:Links:ClientAppUrl"];
            app.Urls[AccountUrlNames.PasswordReset] = "reset-password";
            app.Urls[SquadForgeAccountEmailer.EmailConfirmationUrlName] = "confirm-email";
        });

        Configure<AbpVirtualFileSystemOptions>(options => options.FileSets.AddEmbedded<SquadForgeHttpApiHostModule>(ApplicationName));

        // A reset link is a password substitute in an inbox; it should not stay valid for ABP's default of a day.
        // A confirmation link only proves ownership of the address, so a new user gets a whole day for it.
        Configure<AbpPasswordResetTokenProviderOptions>(options => options.TokenLifespan = TimeSpan.FromHours(2));
        Configure<AbpEmailConfirmationTokenProviderOptions>(options => options.TokenLifespan = TimeSpan.FromHours(24));
        Configure<MailSendLimitOptions>(configuration.GetSection("SquadForge:Mail"));

#if DEBUG
        context.Services.Replace(ServiceDescriptor.Singleton<IEmailSender, NullEmailSender>());
#endif
    }

    /// <summary>
    /// Registering and the mails anyone can trigger pass Cloudflare Turnstile first (Captcha:Turnstile; off without a
    /// secret key). Sign-ups that are never confirmed are removed after a while (SquadForge:UnconfirmedUsers).
    /// </summary>
    private void ConfigureAbuseProtection(ServiceConfigurationContext context, IConfiguration configuration)
    {
        Configure<TurnstileOptions>(configuration.GetSection("Captcha:Turnstile"));
        context.Services.AddHttpClient(TurnstileCaptchaVerifier.HttpClientName, client => client.Timeout = TimeSpan.FromSeconds(10));

        Configure<UnconfirmedUserCleanupOptions>(configuration.GetSection("SquadForge:UnconfirmedUsers"));
    }

    /// <summary><c>/health</c> for the container health check and uptime monitoring: database and Redis.</summary>
    private static void ConfigureHealthChecks(ServiceConfigurationContext context)
    {
        context.Services
            .AddHealthChecks()
            .AddCheck<DatabaseHealthCheck>("database")
            .AddCheck<RedisHealthCheck>("redis");
    }

    public override void OnApplicationInitialization(ApplicationInitializationContext context)
    {
        var app = context.GetApplicationBuilder();
        var env = context.GetEnvironment();
        var configuration = context.GetConfiguration();

        if (configuration.GetValue<bool>("App:BehindReverseProxy"))
        {
            app.UseForwardedHeaders();
        }

        if (env.IsDevelopment())
        {
            app.UseDeveloperExceptionPage();
        }

        app.UseAbpRequestLocalization();
        app.UseCorrelationId();
        app.MapAbpStaticAssets();
        app.UseRouting();
        app.UseCors();
        app.UseAuthentication();
        app.UseAbpOpenIddictValidation();

        if (MultiTenancyConsts.IsEnabled)
        {
            app.UseMultiTenancy();
        }

        app.UseUnitOfWork();
        app.UseAuthorization();

        // The API reference is a development aid; production does not advertise its surface.
        if (env.IsDevelopment())
        {
            app.UseSwagger();
            app.UseAbpSwaggerUI(options =>
            {
                options.SwaggerEndpoint("/swagger/v1/swagger.json", "SquadForge API");
                options.OAuthClientId(configuration[AuthConstants.SwaggerClientIdKey] ?? AuthConstants.DefaultSwaggerClientId);
                options.OAuthScopes(AuthConstants.Scope, "offline_access");
            });
        }

        app.UseAuditing();
        app.UseAbpSerilogEnrichers();
        app.UseConfiguredEndpoints(endpoints => endpoints.MapHealthChecks("/health"));
    }

    public override async Task OnPostApplicationInitializationAsync(ApplicationInitializationContext context)
    {
        await context.AddBackgroundWorkerAsync<UnconfirmedUserCleanupWorker>();
    }
}
