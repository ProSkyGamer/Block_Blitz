#region

using System.Threading;
using Cysharp.Threading.Tasks;
using Runtime.Utility.ConfigManagement;
using Runtime.Utility.LoadingScreen;
using Runtime.Utility.SceneManagement;
using UnityEngine;
using Zenject;

#endregion

namespace Runtime.Infrastructure.EntryPoint
{
    public class GameBootstrapper : IInitializable
    {
        private readonly ILoadingScreen _loadingScreen;
        private readonly SceneSwitcherService _sceneSwitcher;
        private readonly ConfigProviderService _configProvider;

        public GameBootstrapper(
            ILoadingScreen loadingScreen,
            SceneSwitcherService sceneSwitcher,
            ConfigProviderService configProvider)
        {
            _loadingScreen = loadingScreen;
            _sceneSwitcher = sceneSwitcher;
            _configProvider = configProvider;
        }

        public void Initialize()
        {
            SetupAppSettings();

            RunAsync(Application.exitCancellationToken).Forget();
        }

        private static void SetupAppSettings()
        {
            QualitySettings.vSyncCount = 0;
            Application.targetFrameRate = 60;
        }

        private async UniTaskVoid RunAsync(CancellationToken token)
        {
            _loadingScreen.Show();

            await _configProvider.LoadAsync(token);

            _loadingScreen.Hide();

            await _sceneSwitcher.ProcessSwitchTo(Scenes.MainMenu, token: token);
        }
    }
}