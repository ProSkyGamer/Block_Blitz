#region

using Runtime.UI.Gameplay;
using UnityEngine;
using Zenject;

#endregion

namespace Runtime.Gameplay.Installers
{
    public class GameplayUIInstaller : MonoInstaller
    {
        [SerializeField] private GameplayScreenView _screenView;
        [SerializeField] private TileSpritesConfig _tileSprites;

        public override void InstallBindings()
        {
            Container.BindInstance(_screenView);
            Container.BindInstance(_tileSprites);

            Container.Bind<GameplayPresentersFactory>().AsSingle();
            Container.BindInterfacesAndSelfTo<GameplayScreenPresenter>().AsSingle();
        }
    }
}