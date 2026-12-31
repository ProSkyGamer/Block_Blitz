using System.Threading;
using Cysharp.Threading.Tasks;
using Runtime.UI.MainMenu;
using Runtime.Utility.SceneManagement;
using Zenject;

namespace Runtime.MainMenu.Infrastructure.EntryPoint
{
    public class MainMenuBootstrap : SceneBootstrap
    {
        [Inject] private MainMenuScreenPresenter _presenter;

        public override UniTask InitializeAsync(CancellationToken token) => UniTask.CompletedTask;

        public override void Run()
        {
            _presenter.Initialize();
        }
    }
}
