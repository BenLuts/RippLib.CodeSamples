using Microsoft.Extensions.DependencyInjection;

namespace Carter.Poc.Application;

public static class DependencyResolution
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(DependencyResolution).Assembly));
        services.AddCarter();

        return services;
    }
}
