#region

using Runtime.Utility.AssetsLoader;
using Runtime.Utility.ConfigManagement;
using Runtime.Utility.LoadingScreen;
using Runtime.Utility.SceneManagement;
using Zenject;

#endregion

namespace Runtime.Infrastructure.Installers
{
    public class ProjectInstaller : MonoInstaller
    {
        public override void InstallBindings()
        {
            Container.Bind<ILoadingScreen>()
                .FromComponentInNewPrefabResource("Utility/LoadingScreen")
                .AsSingle();

            Container.Bind<SceneLoader>().AsSingle();
            Container.Bind<SceneSwitcherService>().AsSingle();

            Container.BindInterfacesAndSelfTo<ResourcesConfigsLoader>().AsSingle();
            Container.Bind<ResourcesAssetsLoader>().AsSingle();
            Container.Bind<ConfigProviderService>().AsSingle();
        }
    }
}