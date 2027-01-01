using UnityEngine;

namespace Runtime.Configs.Gameplay
{
    public abstract class BoardSettingsConfig : ScriptableObject
    {
        [field: SerializeField]
        public bool IsEndlessTime { get; private set; }

        [SerializeField, Min(0.01f)]
        private float _maxGameTime = 60f;

        [field: SerializeField]
        public Vector2Int SpawnPosition { get; private set; } = new(4, 18);

        [field: SerializeField]
        public bool IsShowingGhost { get; private set; } = true;

        [SerializeField] private BoardScoring _scoring = new();

        public float MaxGameTime => _maxGameTime;
        public BoardScoring Scoring => _scoring;
        public abstract bool DropOnly { get; }
        public virtual bool IsDeletingLines => false;
    }
}
