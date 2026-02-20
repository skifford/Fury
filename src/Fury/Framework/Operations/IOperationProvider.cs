using Fury.Abstractions;

namespace Fury.Framework.Operations;

internal interface IOperationProvider
{
    IOperation? NextOperation();
}