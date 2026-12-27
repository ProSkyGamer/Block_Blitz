using Runtime.Gameplay.Features.Minigames;
using Runtime.Gameplay.Features.Minigames.Tetris;
using UnityEngine;

namespace Runtime.Configs.Gameplay
{
    [CreateAssetMenu(fileName = "TetrisConfig", menuName = "Configs/Gameplay/Tetris/TetrisConfig")]
    public sealed class TetrisConfig : MinigameConfig
    {
        [SerializeField] private GridConfig _gridConfig;
        [SerializeField] private TetrisSettings _settings;
        [SerializeField] private TetrisFiguresConfig _figuresConfig;

        public override GameType GameType => GameType.Tetris;
        public GridConfig GridConfig => _gridConfig;
        public TetrisSettings Settings => _settings;
        public TetrisFiguresConfig FiguresConfig => _figuresConfig;
    }
}
