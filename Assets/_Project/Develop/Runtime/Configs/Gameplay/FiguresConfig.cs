using System;
using System.Collections.Generic;
using UnityEngine;

namespace Runtime.Configs.Gameplay
{
    [CreateAssetMenu(fileName = "FiguresConfig", menuName = "Configs/Gameplay/Figures")]
    public class FiguresConfig : ScriptableObject
    {
        [SerializeField] private FigureData[] _figures = Array.Empty<FigureData>();

        public IReadOnlyList<FigureData> Figures => Array.AsReadOnly(_figures);
    }
}
