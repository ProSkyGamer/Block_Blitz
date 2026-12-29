using Runtime.Gameplay.Features.Minigames;
using UnityEngine;

namespace Runtime.Configs.Gameplay
{
    [CreateAssetMenu(fileName = "TetrikaConfig", menuName = "Configs/Gameplay/Tetrika/Config")]
    public class TetrikaConfig : BoardConfig
    {
        [SerializeField] private TetrikaSettingsConfig _settings;
        [SerializeField] private bool _shrinkOnMatch;

        public TetrikaSettingsConfig Settings => _settings;
        public override GameType GameType => _shrinkOnMatch ? GameType.TetrikaShrink : GameType.Tetrika;
    }
}
