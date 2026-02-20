namespace Fury.Framework.Generation;

internal interface ILoadGenerator : IAsyncDisposable
{
    Task<LoadRunResult> RunAsync(LoadGeneratorRunSettings settings, CancellationToken cancellationToken);
}