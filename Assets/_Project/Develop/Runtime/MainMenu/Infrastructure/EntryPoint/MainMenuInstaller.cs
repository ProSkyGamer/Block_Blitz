using System;
using Runtime.UI;
using Runtime.UI.Core;
using Runtime.UI.MainMenu;
using Zenject;

namespace Runtime.MainMenu.Infrastructure.EntryPoint
{
    public class MainMenuInstaller : MonoInstaller
    {
        public override void InstallBindings()
        {
            Container.Bind<MainMenuUIRoot>()
                .FromComponentInNewPrefabResource("UI/MainMenu/MainMenuUIRoot")
                .AsSingle();
            Container.Bind<MainMenuScreenView>()
                .FromComponentInNewPrefabResource("UI/MainMenu/MainMenuScreenView")
                .UnderTransform(context => context.Container.Resolve<MainMenuUIRoot>().HUDLayer)
                .AsSingle();

            Container.Bind<ViewFactory>().AsSingle();
            Container.Bind<ProjectPresentersFactory>().AsSingle();
            Container.BindInterfacesAndSelfTo<MainMenuPopupService>().AsSingle();
            Container.Bind(typeof(MainMenuScreenPresenter), typeof(IDisposable))
                .To<MainMenuScreenPresenter>().AsSingle();
        }
    }
}
