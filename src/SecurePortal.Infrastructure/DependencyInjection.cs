using Microsoft.Extensions.DependencyInjection;
using SecurePortal.Domain.Accounts;
using SecurePortal.Infrastructure.Persistence;

namespace SecurePortal.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddSingleton<IAccountRepository, InMemoryAccountRepository>();
        
        return services;
    }
}
