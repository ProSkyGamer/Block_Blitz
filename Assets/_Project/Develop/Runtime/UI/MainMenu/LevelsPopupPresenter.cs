using Cysharp.Threading.Tasks;
using Runtime.Gameplay.Features.Minigames;
using Runtime.Gameplay.Infrastructure;
using Runtime.UI.Core;
using Runtime.Utility.SceneManagement;
using UnityEngine;

namespace Runtime.UI.MainMenu
{
    public class LevelsPopupPresenter : PopupPresenterBase
    {
        private readonly LevelsPopupView _view;
        private readonly SceneSwitcherService _sceneSwitcher;
        private bool _canSelect;

        protected override PopupViewBase View => _view;

        public LevelsPopupPresenter(LevelsPopupView view, SceneSwitcherService sceneSwitcher)
        {
            _view = view;
            _sceneSwitcher = sceneSwitcher;
        }

        public override void Initialize()
        {
            _canSelect = true;
            _view.TetrisButton.onClick.AddListener(OnTetrisClicked);
            _view.TetrikaButton.onClick.AddListener(OnTetrikaClicked);
            _view.TetrikaShrinkButton.onClick.AddListener(OnTetrikaShrinkClicked);
            _view.CloseButton.onClick.AddListener(OnCloseClicked);
        }

        private void OnTetrisClicked() => SelectGame(GameType.Tetris);
        private void OnTetrikaClicked() => SelectGame(GameType.Tetrika);
        private void OnTetrikaShrinkClicked() => SelectGame(GameType.TetrikaShrink);

        private void OnCloseClicked()
        {
            if (_canSelect == false)
                return;

            _canSelect = false;
            OnCloseRequested();
        }

        private void SelectGame(GameType gameType)
        {
            if (_canSelect == false)
                return;

            _canSelect = false;
            _sceneSwitcher.ProcessSwitchTo(Scenes.Gameplay, new GameplaySceneArgs(gameType),
                Application.exitCancellationToken).Forget();
        }

        public override void Dispose()
        {
            _view.TetrisButton.onClick.RemoveListener(OnTetrisClicked);
            _view.TetrikaButton.onClick.RemoveListener(OnTetrikaClicked);
            _view.TetrikaShrinkButton.onClick.RemoveListener(OnTetrikaShrinkClicked);
            _view.CloseButton.onClick.RemoveListener(OnCloseClicked);
            base.Dispose();
        }
    }
}
