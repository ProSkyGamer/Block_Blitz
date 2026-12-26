#region

using System;
using System.Threading;
using Cysharp.Threading.Tasks;

#endregion

namespace Runtime.UI.Core
{
    public abstract class PopupPresenterBase : IPresenter
    {
        public event Action<PopupPresenterBase> CloseRequested;

        private CancellationTokenSource _process;

        protected abstract PopupViewBase View { get; }

        public virtual void Initialize()
        {
        }

        public void Show()
        {
            ProcessShow(RestartProcess()).Forget();
        }

        public void Hide(Action callback = null)
        {
            ProcessHide(RestartProcess(), callback).Forget();
        }

        private async UniTaskVoid ProcessShow(CancellationToken token)
        {
            OnPreShow();

            await View.Show().ToUniTask(TweenCancelBehaviour.KillAndCancelAwait, token);

            OnPostShow();
        }

        private async UniTaskVoid ProcessHide(CancellationToken token, Action callback)
        {
            OnPreHide();

            await View.Hide().ToUniTask(TweenCancelBehaviour.KillAndCancelAwait, token);

            OnPostHide();

            callback?.Invoke();
        }

        private CancellationToken RestartProcess()
        {
            KillProcess();
            _process = new CancellationTokenSource();

            return _process.Token;
        }

        private void KillProcess()
        {
            _process?.Cancel();
            _process?.Dispose();
            _process = null;
        }

        protected virtual void OnPreShow()
        {
            View.CloseRequested += OnCloseRequested;
        }

        protected void OnCloseRequested()
        {
            CloseRequested?.Invoke(this);
        }

        protected virtual void OnPostShow()
        {
        }

        protected virtual void OnPreHide()
        {
            View.CloseRequested -= OnCloseRequested;
        }

        protected virtual void OnPostHide()
        {
        }

        public virtual void Dispose()
        {
            View.CloseRequested -= OnCloseRequested;
            KillProcess();
        }
    }
}