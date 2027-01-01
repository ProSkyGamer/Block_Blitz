using System;
using Runtime.UI.Core;

namespace Runtime.UI.Gameplay.Popups
{
    public class GameResultPopupPresenter : PopupPresenterBase
    {
        private readonly GameResultPopupView _view;
        private readonly Action _returnToMenu;
        private bool _canSelect;

        protected override PopupViewBase View => _view;

        public GameResultPopupPresenter(GameResultPopupView view, Action returnToMenu)
        {
            _view = view;
            _returnToMenu = returnToMenu;
        }

        public override void Initialize()
        {
            _canSelect = true;
            _view.RestartButton.onClick.AddListener(OnRestartClicked);
            _view.MainMenuButton.onClick.AddListener(OnMainMenuClicked);
        }

        private void OnRestartClicked()
        {
            if (_canSelect == false)
                return;

            _canSelect = false;
            OnCloseRequested();
        }

        private void OnMainMenuClicked()
        {
            if (_canSelect == false)
                return;

            _canSelect = false;
            _returnToMenu();
        }

        public override void Dispose()
        {
            _view.RestartButton.onClick.RemoveListener(OnRestartClicked);
            _view.MainMenuButton.onClick.RemoveListener(OnMainMenuClicked);
            base.Dispose();
        }
    }
}
