using Moq;

namespace Fury.Tests.Infrastructure;

internal sealed record CallbackMock
{
    public Mock<Func<ValueTask>> Mock { get; } = new();

    public Func<ValueTask> Object => Mock.Object;

    public CallbackMock()
    {
        Mock
            .Setup(callback => callback.Invoke())
            .Returns(ValueTask.CompletedTask);
    }
}