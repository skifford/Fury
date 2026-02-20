using Fury.Abstractions;

namespace Fury.Tests.Infrastructure;

internal sealed class TestBehaviorProfile : IBehaviorProfile
{
    private readonly OperationContext _context = new();

    public IReadOnlyCollection<IOperation> Operations { get; } = new List<IOperation>();

    public TestBehaviorProfile AddOperation<TOperation>(int count = 1) where TOperation : IOperation
    {
        for (var i = 0; i < count; i++)
        {
            var operation = (TOperation)Activator.CreateInstance(typeof(TOperation), _context)!;
            ((List<IOperation>)Operations).Add(operation);
        }

        return this;
    }
}