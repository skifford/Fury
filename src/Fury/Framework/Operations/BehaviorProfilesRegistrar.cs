using Fury.Abstractions;

namespace Fury.Framework.Operations;

internal sealed class BehaviorProfilesRegistrar : IBehaviorProfilesRegistrar
{
    private readonly HashSet<IBehaviorProfile> _profiles = new();

    public int RegisteredProfilesCount => _profiles.Count;

    public int RegisteredOperationsCount => _profiles.SelectMany(profile => profile.Operations).Count();

    public void Register(IEnumerable<IBehaviorProfile> profiles)
    {
        _profiles.UnionWith(profiles);
    }

    public IOperationProvider CreateOperationProvider()
    {
        var operations = _profiles.SelectMany(profile => profile.Operations);
        return new CircularOperationProvider(operations);
    }
}