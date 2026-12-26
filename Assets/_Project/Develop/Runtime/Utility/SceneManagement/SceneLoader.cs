#region

using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine.SceneManagement;
using Zenject;

#endregion

namespace Runtime.Utility.SceneManagement
{
    public class SceneLoader
    {
        private readonly ZenjectSceneLoader _zenjectLoader;

        public SceneLoader(ZenjectSceneLoader zenjectLoader)
        {
            _zenjectLoader = zenjectLoader;
        }

        public UniTask LoadAsync(
            string sceneName,
            LoadSceneMode mode = LoadSceneMode.Single,
            Action<DiContainer> extraBindings = null,
            CancellationToken token = default)
        {
            return _zenjectLoader
                .LoadSceneAsync(sceneName, mode, extraBindings)
                .ToUniTask(cancellationToken: token);
        }

        public UniTask UnloadAsync(string sceneName, CancellationToken token = default)
        {
            return SceneManager.UnloadSceneAsync(sceneName)
                .ToUniTask(cancellationToken: token);
        }
    }
}