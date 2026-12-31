using Runtime.UI.Core;

namespace Runtime.UI.MainMenu
{
    public class MainMenuScreenPresenter : IPresenter
    {
        private readonly MainMenuScreenView _view;
        private readonly MainMenuPopupService _popups;

        public MainMenuScreenPresenter(MainMenuScreenView view, MainMenuPopupService popups)
        {
            _view = view;
            _popups = popups;
        }

        public void Initialize()
        {
            _view.LevelsButton.onClick.AddListener(OnLevelsClicked);
        }

        private void OnLevelsClicked()
        {
            _view.LevelsButton.interactable = false;
            _popups.ShowLevels(OnLevelsClosed);
        }

        private void OnLevelsClosed()
        {
            _view.LevelsButton.interactable = true;
        }

        public void Dispose()
        {
            _view.LevelsButton.onClick.RemoveListener(OnLevelsClicked);
        }
    }
}
