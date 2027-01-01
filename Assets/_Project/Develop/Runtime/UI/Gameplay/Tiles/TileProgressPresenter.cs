using System;
using Runtime.Gameplay.Features.Minigames.Board;
using Runtime.UI.Core;
using Runtime.Utilities.Reactive;

namespace Runtime.UI.Gameplay.Tiles
{
    public abstract class TileProgressPresenter : IPresenter
    {
        private readonly IReadonlyVariable<int> _filled;
        private readonly int _target;
        private IDisposable _subscription;

        protected TileProgressPresenter(FigureBoard board, bool required, int target)
        {
            _filled = required ? board.FilledRequiredTileCount : board.FilledForbiddenTileCount;
            _target = target;
        }

        public void Initialize()
        {
            _subscription = _filled.Subscribe(OnCountChanged);
            ShowProgress(_filled.Value, _target);
        }

        private void OnCountChanged(int previous, int current)
        {
            ShowProgress(current, _target);
        }

        protected abstract void ShowProgress(int filled, int target);

        public void Dispose()
        {
            _subscription?.Dispose();
        }
    }
}
