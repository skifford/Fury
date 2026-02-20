namespace Fury.Framework.Generation;

internal interface ILoadWorker : IAsyncDisposable
{
    Task<TimeSpan> RunAsync(LoadWorkerRunSettings settings, CancellationToken cancellationToken);
}