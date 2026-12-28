using Runtime.Gameplay.Features.Minigames;
using UnityEngine;

namespace Runtime.Configs.Gameplay
{
    [CreateAssetMenu(fileName = "TetrikaConfig", menuName = "Configs/Gameplay/Tetrika/Config")]
    public sealed class TetrikaConfig : TetrisConfig
    {
        [SerializeField] private bool _shrinkOnMatch;

        public override GameType GameType => _shrinkOnMatch ? GameType.TetrikaShrink : GameType.Tetrika;
    }
}
