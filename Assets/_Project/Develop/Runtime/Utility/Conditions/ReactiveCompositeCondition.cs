using System;
using Runtime.Utilities.Reactive;

namespace Runtime.Utility.Conditions
{
    public class ReactiveCompositeCondition<T> : CompositeCondition, IReactiveCondition<T>
    {
        private readonly ReactiveVariable<(T Current, bool Fulfilled)> _progress;
        private readonly IReadonlyVariable<T> _source;
        private readonly IDisposable _valueSubscription;
        private readonly IDisposable _refreshSubscription;

        public IReadonlyVariable<(T Current, bool Fulfilled)> Progress => _progress;
        public T Target { get; }

        public ReactiveCompositeCondition(ICondition condition, IReadonlyVariable<T> source, T target,
            IReadonlyEvent reevaluateOn = null)
        {
            Add(condition);
            _source = source;
            Target = target;
            _progress = new((source.Value, Evaluate()));
            _valueSubscription = source.Subscribe(OnValueChanged);
            _refreshSubscription = reevaluateOn?.Subscribe(Refresh);
        }

        private void OnValueChanged(T previous, T current) => Refresh();

        private void Refresh()
        {
            _progress.Value = (_source.Value, Evaluate());
        }

        public void Dispose()
        {
            _valueSubscription.Dispose();
            _refreshSubscription?.Dispose();
        }
    }
}
