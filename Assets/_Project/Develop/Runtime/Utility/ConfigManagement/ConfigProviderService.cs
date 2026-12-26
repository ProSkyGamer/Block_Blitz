#region

using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using Unity.VisualScripting;

#endregion

namespace Runtime.Utility.ConfigManagement
{
    public class ConfigProviderService
    {
        private readonly List<IConfigsLoader> _configsLoaders;

        private readonly Dictionary<Type, object> _configs = new();

        public ConfigProviderService(List<IConfigsLoader> configsLoaders)
        {
            _configsLoaders = new List<IConfigsLoader>(configsLoaders);
        }

        public async UniTask LoadAsync(CancellationToken cancellationToken)
        {
            _configs.Clear();

            foreach (IConfigsLoader configsLoader in _configsLoaders)
            {
                await configsLoader.LoadAsync(cancellationToken, loadedConfig => _configs.AddRange(loadedConfig));
            }
        }

        public T GetConfig<T>() where T : class
        {
            if (_configs.ContainsKey(typeof(T)) == false)
                throw new NullReferenceException($"Config of type {typeof(T)} not found");

            return (T)_configs[typeof(T)];
        }
    }
}