#region

using System;
using UnityEngine;
using UnityEngine.InputSystem;

#endregion

namespace Runtime.Configs.Gameplay
{
    [CreateAssetMenu(fileName = "GameplayInputConfig", menuName = "Configs/Gameplay/Input")]
    public class GameplayInputConfig : ScriptableObject
    {
        [Serializable]
        public class Binding
        {
            [SerializeField]
            private Key[] _keys = Array.Empty<Key>();

            [field: SerializeField]
            public bool EnableRepeat { get; private set; } = true;

            [SerializeField, Min(0), Tooltip("Seconds before the first repeat.")]
            private float _initialDelay;

            [SerializeField, Min(0.01f), Tooltip("Seconds between subsequent repeats.")]
            private float _repeatInterval;

            public ReadOnlySpan<Key> Keys => _keys;
            public float InitialDelay => _initialDelay;
            public float RepeatInterval => _repeatInterval;

            public Binding(float initialDelay, float repeatInterval, params Key[] keys)
            {
                _keys = (Key[])keys.Clone();
                _initialDelay = initialDelay;
                _repeatInterval = repeatInterval;
            }
        }

        [field: SerializeField] public Binding MoveLeft { get; private set; } = new(0.25f, 0.08f, Key.A, Key.LeftArrow);
        [field: SerializeField] public Binding MoveRight { get; private set; } = new(0.25f, 0.08f, Key.D, Key.RightArrow);
        [field: SerializeField] public Binding MoveDown { get; private set; } = new(0.15f, 0.05f, Key.S, Key.DownArrow);
        [field: SerializeField] public Binding Drop { get; private set; } = new(0.6f, 0.4f, Key.Space);
        [field: SerializeField] public Binding RotateLeft { get; private set; } = new(0.35f, 0.15f, Key.Q);
        [field: SerializeField] public Binding RotateRight { get; private set; } = new(0.35f, 0.15f, Key.E);
    }
}