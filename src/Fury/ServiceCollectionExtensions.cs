using Fury.Framework.Generation;
using Fury.Framework.Operations;
using Fury.Framework.Statistics.Realtime;
using Microsoft.Extensions.DependencyInjection;

namespace Fury;

internal static class ServiceCollectionExtensions
{
    public static IServiceCollection AddLoadGenerationServices(
        this IServiceCollection services,
        IBehaviorProfilesRegistrar registrar)
    {
        services.AddSingleton<IRealtimeStatisticsService, RealtimeStatisticsService>(provider =>
        {
            var service = new RealtimeStatisticsService();
            service.RegisterHandlers(provider.GetServices<IRealtimeStatisticsHandler>());
            return service;
        });

        services.AddSingleton(registrar);
        services.AddSingleton<ILoadGenerator, LoadGenerator>();

        return services;
    }
}