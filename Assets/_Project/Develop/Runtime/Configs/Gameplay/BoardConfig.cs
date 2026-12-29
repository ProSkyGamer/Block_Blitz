using UnityEngine;

namespace Runtime.Configs.Gameplay
{
    public abstract class BoardConfig : MinigameConfig
    {
        [SerializeField] private GridConfig _gridConfig;
        [SerializeField] private FiguresConfig _figuresConfig;

        public GridConfig GridConfig => _gridConfig;
        public FiguresConfig FiguresConfig => _figuresConfig;
    }
}
