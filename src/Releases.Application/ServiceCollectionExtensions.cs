using Microsoft.Extensions.DependencyInjection;
using Releases.Application.Interfaces.Services;
using Releases.Application.Services;

namespace Releases.Application;

public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Registers all Application layer services.
    /// Call this from Program.cs after AddInfrastructure():
    ///   builder.Services.AddApplication();
    /// IJwtService is registered separately in Program.cs because its implementation
    /// (JwtService) lives in Releases.Api where the JWT package is available.
    /// </summary>
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<IActivityService, ActivityService>();
        services.AddScoped<IPartnerService, PartnerService>();
        services.AddScoped<IUserProfileService, UserProfileService>();
        services.AddScoped<IAdminService, AdminService>();
        services.AddScoped<ILookupService, LookupService>();
        return services;
    }
}
