using Fury.Abstractions;

namespace Fury.Demo;

internal sealed class DelayBehaviorProfile : IBehaviorProfile
{
    private readonly OperationContext _context = new();

    public IReadOnlyCollection<IOperation> Operations { get; }

    public DelayBehaviorProfile()
    {
        Operations = [new RandomDelayOperation(_context)];
    }
}