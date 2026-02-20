using Fury.Abstractions;

namespace Fury.Tests.Infrastructure.Operations;

internal sealed record TestSuccessOperation(OperationContext Context) : IOperation
{
    public string Name => nameof(TestSuccessOperation);

    public TimeSpan Timeout => TimeSpan.FromSeconds(1);

    public ValueTask<OperationResult> RunAsync(CancellationToken cancellationToken)
    {
        return ValueTask.FromResult(new OperationResult
        {
            ResultType = OperationResultType.Success
        });
    }
}