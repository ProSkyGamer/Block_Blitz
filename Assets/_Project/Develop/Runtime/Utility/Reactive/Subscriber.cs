#region

using System;

#endregion

namespace Runtime.Utilities.Reactive
{
    public class Subscriber<T, K> : IDisposable
    {
        private Action<T, K> _handler;
        private Action<Subscriber<T, K>> _onDispose;

        public Subscriber(Action<T, K> handler, Action<Subscriber<T, K>> onDispose)
        {
            _handler = handler;
            _onDispose = onDispose;
        }

        public void Invoke(T value, K key)
        {
            _handler?.Invoke(value, key);
        }

        public void Dispose()
        {
            _handler = null;
            _onDispose?.Invoke(this);
            _onDispose = null;
        }
    }

    public class Subscriber<T> : IDisposable
    {
        private Action<T> _handler;
        private Action<Subscriber<T>> _onDispose;

        public Subscriber(Action<T> handler, Action<Subscriber<T>> onDispose)
        {
            _handler = handler;
            _onDispose = onDispose;
        }

        public void Invoke(T value)
        {
            _handler?.Invoke(value);
        }

        public void Dispose()
        {
            _handler = null;
            _onDispose?.Invoke(this);
            _onDispose = null;
        }
    }

    public class Subscriber : IDisposable
    {
        private Action _handler;
        private Action<Subscriber> _onDispose;

        public Subscriber(Action handler, Action<Subscriber> onDispose)
        {
            _handler = handler;
            _onDispose = onDispose;
        }

        public void Invoke()
        {
            _handler?.Invoke();
        }

        public void Dispose()
        {
            _handler = null;
            _onDispose?.Invoke(this);
            _onDispose = null;
        }
    }
}
