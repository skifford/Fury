using Fury.Abstractions;

namespace Fury.Tests.Infrastructure.Operations;

internal sealed record TestDelayOperation(TimeSpan Delay, OperationContext Context) : IOperation
{
    public string Name => nameof(TestDelayOperation);

    public TimeSpan Timeout => TimeSpan.FromSeconds(1);

    public async ValueTask<OperationResult> RunAsync(CancellationToken cancellationToken)
    {
        var timer = new PeriodicTimer(Delay);

        try
        {
            await timer.WaitForNextTickAsync(cancellationToken).ConfigureAwait(false);

            return new OperationResult
            {
                ResultType = OperationResultType.Success,
            };
        }
        catch (Exception exception) when (exception is TaskCanceledException or OperationCanceledException)
        {
            return new OperationResult
            {
                ResultType = OperationResultType.Cancelled,
                ErrorMessage = exception.Message
            };
        }
        catch (Exception exception)
        {
            return new OperationResult
            {
                ResultType = OperationResultType.Error,
                ErrorMessage = exception.Message
            };
        }
        finally
        {
            timer.Dispose();
        }
    }
}