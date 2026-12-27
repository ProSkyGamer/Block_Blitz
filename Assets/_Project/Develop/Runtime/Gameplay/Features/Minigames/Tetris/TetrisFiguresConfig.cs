using System;
using UnityEngine;

namespace Runtime.Gameplay.Features.Minigames.Tetris
{
    [CreateAssetMenu(fileName = "TetrisFigures", menuName = "Configs/Gameplay/Tetris/Figures")]
    public class TetrisFiguresConfig : ScriptableObject
    {
        public FigureData[] Figures = Array.Empty<FigureData>();
    }
}
