#region

using Runtime.Gameplay.Features.Grid;
using Runtime.Gameplay.Features.Minigames;
using Runtime.Gameplay.Features.Minigames.Tetris;
using Runtime.Gameplay.Features.Minigames.Tetris.Figures;
using Runtime.Gameplay.Features.Minigames.Tetris.Results;
using UnityEngine;
using Zenject;

#endregion

namespace Runtime.Gameplay.Installers
{
    public class TetrisMinigameInstaller : MonoInstaller
    {
        [SerializeField] private GridConfig _gridConfig;
        [SerializeField] private TetrisSettings _settings;

        public override void InstallBindings()
        {
            Container.BindInstance(_gridConfig);
            Container.BindInstance(_settings);

            Container.Bind<TilesGrid>().AsSingle();
            Container.Bind<IFigureProvider>().To<RandomFigureProvider>().AsSingle();
            Container.Bind<FigureSpawner>().AsSingle();
            Container.Bind<FigureFaller>().AsSingle();
            Container.Bind<GhostFigure>().AsSingle().NonLazy();
            Container.Bind<TetrisController>().AsSingle();
            Container.Bind<TetrisBoard>().AsSingle();
            Container.Bind(typeof(TetrisMinigame), typeof(MinigameBase)).To<TetrisMinigame>().AsSingle();

            InstallResult();
            InstallRules();
        }

        protected virtual void InstallResult()
        {
            Container.Bind<ITetrisResult>().To<TetrisResult>().AsSingle();
        }

        protected virtual void InstallRules()
        {
            // Container.Bind<IBoardRule>().To<YourRule>().AsSingle();
        }
    }
}