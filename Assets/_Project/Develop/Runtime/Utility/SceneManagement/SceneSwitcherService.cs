#region

using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using Runtime.Utility.LoadingScreen;
using UnityEngine.SceneManagement;
using Zenject;
using Object = UnityEngine.Object;

#endregion

namespace Runtime.Utility.SceneManagement
{
    public class SceneSwitcherService
    {
        private readonly SceneLoader _sceneLoader;
        private readonly ILoadingScreen _loadingScreen;

        public SceneSwitcherService(SceneLoader sceneLoader, ILoadingScreen loadingScreen)
        {
            _sceneLoader = sceneLoader;
            _loadingScreen = loadingScreen;
        }

        public async UniTask ProcessSwitchTo(
            string sceneName,
            ISceneArgs sceneArgs = null,
            CancellationToken token = default)
        {
            _loadingScreen.Show();

            await _sceneLoader.LoadAsync(Scenes.Empty, token: token);

            await _sceneLoader.LoadAsync(
                sceneName,
                LoadSceneMode.Single,
                container => BindArgs(container, sceneArgs),
                token);

            await UniTask.NextFrame(token);

            SceneBootstrap sceneBootstrap = Object.FindAnyObjectByType<SceneBootstrap>();

            if (sceneBootstrap == null)
                throw new InvalidOperationException($"Scene {sceneName} doesn't have a bootstrap!");

            await sceneBootstrap.InitializeAsync(token);

            _loadingScreen.Hide();

            sceneBootstrap.Run();
        }

        private static void BindArgs(DiContainer container, ISceneArgs sceneArgs)
        {
            if (sceneArgs == null)
                return;

            container.BindInterfacesAndSelfTo(sceneArgs.GetType()).FromInstance(sceneArgs);
        }
    }
}