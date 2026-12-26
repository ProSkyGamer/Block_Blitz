#region

using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using Runtime.Utility.AssetsLoader;
using UnityEngine;

#endregion

namespace Runtime.Utility.ConfigManagement
{
    public class ResourcesConfigsLoader : IConfigsLoader
    {
        private readonly ResourcesAssetsLoader _resourcesAssetsLoader;

        private readonly Dictionary<Type, string> _configToString = new()
        {
        };

        public ResourcesConfigsLoader(ResourcesAssetsLoader resourcesAssetsLoader)
        {
            _resourcesAssetsLoader = resourcesAssetsLoader;
        }

        public async UniTask LoadAsync(Action<Dictionary<Type, object>> callback)
        {
        }

        public async UniTask LoadAsync(CancellationToken cancellationToken, Action<Dictionary<Type, object>> callback)
        {
            Dictionary<Type, object> loaded = new();

            foreach (KeyValuePair<Type, string> configPath in _configToString)
            {
                ScriptableObject config = _resourcesAssetsLoader.Load<ScriptableObject>(configPath.Value);
                loaded.Add(configPath.Key, config);

                await UniTask.NextFrame();
            }

            callback?.Invoke(loaded);
        }
    }
}