using Fury.Abstractions;

namespace Fury.Framework.Operations;

internal sealed class CircularOperationProvider(IEnumerable<IOperation> operations) : IOperationProvider
{
    private readonly Queue<IOperation> _queue = new(operations);

    public IOperation? NextOperation()
    {
        if (_queue.TryDequeue(out var operation))
        {
            _queue.Enqueue(operation);
        }

        return operation;
    }
}