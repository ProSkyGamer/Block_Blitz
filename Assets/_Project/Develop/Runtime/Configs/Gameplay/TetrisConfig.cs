using Runtime.Gameplay.Features.Minigames;
using UnityEngine;

namespace Runtime.Configs.Gameplay
{
    [CreateAssetMenu(fileName = "TetrisConfig", menuName = "Configs/Gameplay/Tetris/TetrisConfig")]
    public class TetrisConfig : BoardConfig
    {
        [SerializeField] private TetrisSettingsConfig _settings;

        public override GameType GameType => GameType.Tetris;
        public TetrisSettingsConfig Settings => _settings;
    }
}
