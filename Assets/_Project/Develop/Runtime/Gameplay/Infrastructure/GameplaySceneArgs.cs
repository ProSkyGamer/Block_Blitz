using Runtime.Gameplay.Features.Minigames;
using Runtime.Utility.SceneManagement;

namespace Runtime.Gameplay.Infrastructure
{
    public class GameplaySceneArgs : ISceneArgs
    {
        public GameType GameType { get; }

        public GameplaySceneArgs(GameType gameType = GameType.Tetris)
        {
            GameType = gameType;
        }
    }
}
