using Fury.Abstractions;

namespace Fury.Framework.Operations;

internal interface IBehaviorProfilesRegistrar
{
    int RegisteredProfilesCount { get; }
    int RegisteredOperationsCount { get; }
    void Register(IEnumerable<IBehaviorProfile> profiles);
    IOperationProvider CreateOperationProvider();
}