using Fury.Abstractions;

namespace Fury.Tests.Infrastructure.Operations;

internal sealed record TestCancelledOperation(OperationContext Context) : IOperation
{
    public string Name => nameof(TestCancelledOperation);

    public TimeSpan Timeout => TimeSpan.FromSeconds(1);

    public ValueTask<OperationResult> RunAsync(CancellationToken cancellationToken)
    {
        return ValueTask.FromResult(new OperationResult
        {
            ResultType = OperationResultType.Cancelled
        });
    }
}