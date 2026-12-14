
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using TheTrace.Data.Cases;
using TheTrace.Data.Volunteers;

namespace TheTrace.Data.Shared;

public static class DataServiceCollectionExtensions
{
    /// <summary>
    /// Regjistron shtresën e të dhënave. Thirret vetëm nga Business (AddTheTraceBusiness),
    /// kështu që Presentation nuk e referon kurrë Data drejtpërdrejt.
    /// </summary>
    public static IServiceCollection AddTheTraceData(this IServiceCollection services, string connectionString)
    {
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                "Lidhja me bazën e të dhënave mungon. Vendose ConnectionStrings:Default me User Secrets ose variabël mjedisi.");
        }

        services.AddDbContext<TheTraceDbContext>(options =>
            options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

        // E përbashkët
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<ISkillRepository, SkillRepository>();
        services.AddScoped<IAuditRepository, AuditRepository>();
        services.AddScoped<IDatabaseInitializer, DatabaseInitializer>();

        // Moduli A
        services.AddScoped<ICaseRepository, CaseRepository>();

        // Moduli B
        services.AddScoped<IVolunteerRepository, VolunteerRepository>();
        services.AddScoped<IInvitationRepository, InvitationRepository>();

        return services;
    }
}

