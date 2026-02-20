using Microsoft.Extensions.DependencyInjection;

namespace Fury.Tests.IntegrationTests;

public abstract class BaseTest
{
    protected IServiceProvider ServiceProvider { get; }

    protected CancellationTokenSource Lifetime { get; }

    protected BaseTest()
    {
        ServiceProvider = new ServiceCollection()
            .AddSingleton<CancellationTokenSource>()
            .BuildServiceProvider();

        Lifetime = ServiceProvider.GetRequiredService<CancellationTokenSource>();
    }
}