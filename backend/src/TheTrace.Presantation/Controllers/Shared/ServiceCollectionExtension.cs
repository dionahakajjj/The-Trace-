using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using TheTrace.Business.Cases;
using TheTrace.Business.Cases.Events;
using TheTrace.Business.Shared;
using TheTrace.Business.Volunteers;
using TheTrace.Business.Volunteers.Matching;
using TheTrace.Data.Shared;

namespace TheTrace.Business;

/// <summary>
/// Pika e vetme e regjistrimit për shtresën e biznesit. Presentation thërret vetëm këtë metodë,
/// kështu që nuk ka nevojë t'i referohet shtresës Data (arkitektura me shtresa).
/// </summary>
public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddTheTraceBusiness(this IServiceCollection services, IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configuration);

        services.AddTheTraceData(configuration.GetConnectionString("Default") ?? "");

        services.Configure<JwtOptions>(configuration.GetSection("Jwt"));
        services.Configure<AppOptions>(configuration.GetSection("App"));
        services.Configure<MatchingOptions>(configuration.GetSection("Matching"));
        services.Configure<EmailOptions>(configuration.GetSection("Email"));
        services.Configure<SeedOptions>(configuration.GetSection("Seed"));

        // E përbashkët
        services.AddSingleton<IClock, SystemClock>();
        services.AddSingleton<IPasswordHasher, Pbkdf2PasswordHasher>();
        services.AddSingleton<ITotpService, TotpService>();
        services.AddSingleton<ITokenService, JwtTokenService>();
        services.AddSingleton<ICaptchaVerifier, NoOpCaptchaVerifier>();
        services.AddScoped<IEmailSender, DevOutboxEmailSender>();
        services.AddScoped<IAuditLogger, AuditLogger>();
        services.AddScoped<IAuditQueryService, AuditQueryService>();
        services.AddScoped<ISkillCatalogService, SkillCatalogService>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IDataSeeder, DataSeeder>();
        services.AddScoped<IStartupInitializer, StartupInitializer>();

        // Moduli A · Rastet dhe Operacionet (Diona Hakaj)
        // Subjekti i Observer-it është singleton; moduli B e abonon më poshtë.
        services.AddSingleton<ICaseEventPublisher>(sp =>
        {
            var publisher = new CaseEventPublisher(sp.GetRequiredService<ILogger<CaseEventPublisher>>());
            publisher.Subscribe(new MobilizationCaseObserver(sp.GetRequiredService<IServiceScopeFactory>()));
            return publisher;
        });
        services.AddScoped<OperationLogService>();
        services.AddScoped<CaseIntakeService>();
        services.AddScoped<CaseLifecycleService>();
        services.AddScoped<SearchAreaService>();
        services.AddScoped<CasePublicationService>();
        services.AddScoped<CaseQueryService>();
        services.AddScoped<ICaseQueryService>(sp => sp.GetRequiredService<CaseQueryService>());
        services.AddScoped<ICaseReadService>(sp => sp.GetRequiredService<CaseQueryService>());
        services.AddScoped<ICaseOperationsFacade, CaseOperationsFacade>();

        // Moduli B · Vullnetarët dhe Mobilizimi (Eliza Halili)
        services.AddScoped<IMatchingStrategy>(sp =>
        {
            var o = sp.GetRequiredService<Microsoft.Extensions.Options.IOptions<MatchingOptions>>().Value;
            return new CompositeMatchingStrategy(new[]
            {
                new WeightedStrategy(new SkillMatchStrategy(), o.SkillWeight),
                new WeightedStrategy(new ProximityStrategy(o.MaxDistanceKm), o.ProximityWeight),
                new WeightedStrategy(new AvailabilityStrategy(), o.AvailabilityWeight)
            });
        });
        services.AddScoped<MatchingEngine>();
        services.AddScoped<IVolunteerApplicationService, VolunteerApplicationService>();
        services.AddScoped<IVolunteerProfileService, VolunteerProfileService>();
        services.AddScoped<IMobilizationService, MobilizationService>();
        services.AddScoped<IMissionService, MissionService>();

        return services;
    }
}
