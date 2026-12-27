using System;
using System.Collections.Generic;
using Runtime.Gameplay.Features.Minigames;
using UnityEngine;

namespace Runtime.Configs.Gameplay
{
    [CreateAssetMenu(fileName = "AllMinigamesConfigs", menuName = "Configs/Gameplay/AllMinigamesConfigs")]
    public sealed class AllMinigamesConfigs : ScriptableObject
    {
        [SerializeField] private List<MinigameConfig> _minigameConfigs = new();

        public int TotalMinigames => _minigameConfigs.Count;

        public MinigameConfig GetMinigameConfigBy(int index)
        {
            MinigameConfig config = _minigameConfigs[index];
            if (config == null)
                throw new InvalidOperationException($"Missing minigame config at index {index} in {name}.");

            return config;
        }

        public MinigameConfig GetMinigameConfigBy(GameType gameType)
        {
            MinigameConfig match = null;
            for (int i = 0; i < TotalMinigames; i++)
            {
                MinigameConfig config = GetMinigameConfigBy(i);
                if (config.GameType != gameType)
                    continue;

                if (match != null)
                    throw new InvalidOperationException($"Multiple configs for {gameType} in {name}.");

                match = config;
            }

            return match ?? throw new KeyNotFoundException($"No config for {gameType} in {name}.");
        }
    }
}
