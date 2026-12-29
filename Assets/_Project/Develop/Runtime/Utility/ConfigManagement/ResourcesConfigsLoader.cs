#region

using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using Runtime.Configs.Gameplay;
using Runtime.Utility.AssetsLoader;
using UnityEngine;

#endregion

namespace Runtime.Utility.ConfigManagement
{
    public class ResourcesConfigsLoader : IConfigsLoader
    {
        private readonly ResourcesAssetsLoader _resourcesAssetsLoader;

        private readonly Dictionary<Type, string> _configPaths = new()
        {
            { typeof(GameplayInputConfig), "Configs/Gameplay/GameplayInputConfig" },
            { typeof(TileSpritesConfig), "Configs/Gameplay/TileSpritesConfig" },
            { typeof(AllMinigamesConfig), "Configs/Gameplay/Minigames/AllMinigamesConfigs" }
        };

        public ResourcesConfigsLoader(ResourcesAssetsLoader resourcesAssetsLoader)
        {
            _resourcesAssetsLoader = resourcesAssetsLoader;
        }

        public async UniTask LoadAsync(CancellationToken cancellationToken, Action<Dictionary<Type, object>> callback)
        {
            Dictionary<Type, object> loaded = new();

            foreach (KeyValuePair<Type, string> configPath in _configPaths)
            {
                cancellationToken.ThrowIfCancellationRequested();
                ScriptableObject config = _resourcesAssetsLoader.Load<ScriptableObject>(configPath.Value);

                if (config == null || configPath.Key.IsInstanceOfType(config) == false)
                    throw new InvalidOperationException($"Expected {configPath.Key.Name} at Resources/{configPath.Value}.");

                loaded.Add(configPath.Key, config);

                await UniTask.NextFrame(cancellationToken);
            }

            callback?.Invoke(loaded);
        }
    }
}
