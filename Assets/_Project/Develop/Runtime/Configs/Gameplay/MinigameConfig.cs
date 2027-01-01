using System;
using System.Collections.Generic;
using Runtime.Configs.Gameplay.Conditions;
using Runtime.Gameplay.Features.Minigames;
using UnityEngine;

namespace Runtime.Configs.Gameplay
{
    public abstract class MinigameConfig : ScriptableObject
    {
        [SerializeField] private WinConditionConfig[] _winConditions = Array.Empty<WinConditionConfig>();
        [SerializeField] private LossConditionConfig[] _lossConditions = Array.Empty<LossConditionConfig>();

        public IReadOnlyList<WinConditionConfig> WinConditions => _winConditions;
        public IReadOnlyList<LossConditionConfig> LossConditions => _lossConditions;
        public abstract GameType GameType { get; }
    }
}
