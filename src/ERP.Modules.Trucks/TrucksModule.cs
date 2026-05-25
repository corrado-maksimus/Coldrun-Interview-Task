using System.Reflection;
using ERP.Modules.Trucks.Api;
using ERP.Modules.Trucks.Application.Interfaces;
using ERP.Modules.Trucks.Infrastructure;
using ERP.SharedKernel.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace ERP.Modules.Trucks;

public static class TrucksModule
{
    public static Assembly ConfigurationAssembly => typeof(TrucksModule).Assembly;

    public static IServiceCollection AddTrucksModule(this IServiceCollection services)
    {
        services.Scan(scan => scan
            .FromAssemblies(typeof(TrucksModule).Assembly)
            .AddClasses(c => c.Where(t => t.Name.EndsWith("Handler")))
            .AsSelf()
            .WithScopedLifetime());

        services.AddScoped<ITruckRepository, TruckRepository>();
        services.AddSingleton<IEndpointDefinition, TrucksEndpoints>();

        return services;
    }
}
