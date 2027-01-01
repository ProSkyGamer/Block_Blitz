#region

using System;
using Runtime.UI.CommonView;
using Runtime.UI.Gameplay.Popups;
using Runtime.UI.MainMenu;
using Runtime.Utility.SceneManagement;
using Runtime.Utilities.Reactive;

#endregion

namespace Runtime.UI
{
    public class ProjectPresentersFactory
    {
        public GameResultPopupPresenter CreateGameResultPopup(GameResultPopupView view, Action returnToMenu)
        {
            return new GameResultPopupPresenter(view, returnToMenu);
        }

        public LevelsPopupPresenter CreateLevelsPopup(LevelsPopupView view, SceneSwitcherService sceneSwitcher)
        {
            return new LevelsPopupPresenter(view, sceneSwitcher);
        }

        public DoubleTextPresenter<T> CreateDoubleTextPresenter<T>(DoubleTextView view, IReadonlyVariable<T> variable, string name)
        {
            return new DoubleTextPresenter<T>(view, variable, name);
        }
    }
}
