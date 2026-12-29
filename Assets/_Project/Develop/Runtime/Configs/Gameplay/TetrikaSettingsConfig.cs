using UnityEngine;

namespace Runtime.Configs.Gameplay
{
    [CreateAssetMenu(fileName = "TetrikaSettingsConfig", menuName = "Configs/Gameplay/Tetrika/Settings")]
    public class TetrikaSettingsConfig : BoardSettingsConfig
    {
        public override bool DropOnly => true;
    }
}
