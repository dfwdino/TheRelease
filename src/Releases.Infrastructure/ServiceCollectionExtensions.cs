using Microsoft.Extensions.DependencyInjection;
using Releases.Application.Interfaces.Repositories;
using Releases.Application.Interfaces.Services;
using Releases.Infrastructure.Data;
using Releases.Infrastructure.Repositories;
using Releases.Infrastructure.Services;

namespace Releases.Infrastructure;

public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Registers all Infrastructure services -- repositories, connection factory,
    /// and the server-side password hasher.
    /// Call this from Program.cs in Releases.Api:
    ///   builder.Services.AddInfrastructure(builder.Configuration.GetConnectionString("Releases")!);
    /// </summary>
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        string connectionString)
    {
        // Singleton is correct here -- DbConnectionFactory holds only the connection string
        // string (immutable). SqlConnection instances are created fresh per call.
        services.AddSingleton(new DbConnectionFactory(connectionString));

        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IUserProfileRepository, UserProfileRepository>();
        services.AddScoped<IUserActivityRepository, UserActivityRepository>();
        services.AddScoped<IUserPartnerRepository, UserPartnerRepository>();
        services.AddScoped<IUserPartnerSTDStatusRepository, UserPartnerSTDStatusRepository>();
        services.AddScoped<IAdminRepository, AdminRepository>();
        services.AddScoped<ILookupRepository, LookupRepository>();

        services.AddSingleton<IPasswordHasher, PasswordHasher>();

        return services;
    }
}
