using Fury.Abstractions;

namespace Fury.Demo;

internal sealed record RandomDelayOperation(OperationContext Context) : IOperation
{
    private static readonly Random Random = new();
    private static readonly TimeSpan ErrorThreshold = TimeSpan.FromMilliseconds(190);
    private static readonly TimeSpan TimeoutThreshold = TimeSpan.FromMilliseconds(200);

    public string Name => nameof(RandomDelayOperation);

    public TimeSpan Timeout => TimeoutThreshold;

    public async ValueTask<OperationResult> RunAsync(CancellationToken cancellationToken)
    {
        var period = TimeSpan.FromMilliseconds(Random.Next(1, 210));
        var timer = new PeriodicTimer(period);

        try
        {
            await timer.WaitForNextTickAsync(cancellationToken).ConfigureAwait(false);

            var resultType = OperationResultType.Unknown;
            var errorMessage = string.Empty;
            if (timer.Period < ErrorThreshold)
            {
                resultType = OperationResultType.Success;
            }
            else if (timer.Period < TimeoutThreshold)
            {
                resultType = OperationResultType.Error;
                errorMessage = "Too long response";
            }
            else if (timer.Period > TimeoutThreshold)
            {
                resultType = OperationResultType.Timeout;
                errorMessage = "Timeout response";
            }

            return new OperationResult
            {
                ResultType = resultType,
                ErrorMessage = errorMessage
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