using Runtime.Gameplay.Features.Minigames;
using UnityEngine;

namespace Runtime.Configs.Gameplay
{
    public abstract class MinigameConfig : ScriptableObject
    {
        public abstract GameType GameType { get; }
    }
}
