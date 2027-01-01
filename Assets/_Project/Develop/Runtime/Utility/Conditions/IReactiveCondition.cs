using System;
using Runtime.Utilities.Reactive;

namespace Runtime.Utility.Conditions
{
    public interface IReactiveCondition<T> : ICondition, IDisposable
    {
        IReadonlyVariable<(T Current, bool Fulfilled)> Progress { get; }
        T Target { get; }
    }
}
