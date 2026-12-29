using UnityEngine;
using UnityEngine.Serialization;

namespace Runtime.Configs.Gameplay
{
    public abstract class BoardSettingsConfig : ScriptableObject
    {
        [field: SerializeField, FormerlySerializedAs("IsEndlessTime")]
        public bool IsEndlessTime { get; private set; }

        [SerializeField, Min(0.01f), FormerlySerializedAs("MaxGameTime")]
        private float _maxGameTime = 60f;

        [field: SerializeField, FormerlySerializedAs("SpawnPosition")]
        public Vector2Int SpawnPosition { get; private set; } = new(4, 18);

        [field: SerializeField, FormerlySerializedAs("IsShowingGhost")]
        public bool IsShowingGhost { get; private set; } = true;

        [SerializeField, FormerlySerializedAs("Scoring")] private BoardScoring _scoring = new();

        public float MaxGameTime => _maxGameTime;
        public BoardScoring Scoring => _scoring;
        public abstract bool DropOnly { get; }
        public virtual bool IsDeletingLines => false;
    }
}
