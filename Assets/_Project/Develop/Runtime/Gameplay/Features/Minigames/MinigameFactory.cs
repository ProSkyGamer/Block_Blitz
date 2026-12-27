using System;
using Runtime.Gameplay.Features.Minigames.Tetris;
using Zenject;

namespace Runtime.Gameplay.Features.Minigames
{
    public sealed class MinigameFactory : IFactory<GameType, MinigameBase>
    {
        private readonly DiContainer _container;

        public MinigameFactory(DiContainer container)
        {
            _container = container;
        }

        public MinigameBase Create(GameType gameType)
        {
            return gameType switch
            {
                GameType.Tetris => _container.Instantiate<TetrisMinigame>(),
                _ => throw new ArgumentOutOfRangeException(nameof(gameType), gameType, "Unsupported minigame")
            };
        }
    }
}
