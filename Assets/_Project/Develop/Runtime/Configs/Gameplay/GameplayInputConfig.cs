#region

using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Serialization;

#endregion

namespace Runtime.Configs.Gameplay
{
    [CreateAssetMenu(fileName = "GameplayInputConfig", menuName = "Configs/Gameplay/Input")]
    public class GameplayInputConfig : ScriptableObject
    {
        [Serializable]
        public class Binding
        {
            [SerializeField, FormerlySerializedAs("Keys"), FormerlySerializedAs("<Keys>k__BackingField")]
            private Key[] _keys = Array.Empty<Key>();

            [field: SerializeField, FormerlySerializedAs("EnableRepeat")]
            public bool EnableRepeat { get; private set; } = true;

            [SerializeField, FormerlySerializedAs("InitialDelay"), Min(0), Tooltip("Seconds before the first repeat.")]
            private float _initialDelay;

            [SerializeField, FormerlySerializedAs("RepeatInterval"), Min(0.01f), Tooltip("Seconds between subsequent repeats.")]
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

        [field: SerializeField, FormerlySerializedAs("MoveLeft")] public Binding MoveLeft { get; private set; } = new(0.25f, 0.08f, Key.A, Key.LeftArrow);
        [field: SerializeField, FormerlySerializedAs("MoveRight")] public Binding MoveRight { get; private set; } = new(0.25f, 0.08f, Key.D, Key.RightArrow);
        [field: SerializeField, FormerlySerializedAs("MoveDown")] public Binding MoveDown { get; private set; } = new(0.15f, 0.05f, Key.S, Key.DownArrow);
        [field: SerializeField, FormerlySerializedAs("Drop")] public Binding Drop { get; private set; } = new(0.6f, 0.4f, Key.Space);
        [field: SerializeField, FormerlySerializedAs("RotateLeft")] public Binding RotateLeft { get; private set; } = new(0.35f, 0.15f, Key.Q);
        [field: SerializeField, FormerlySerializedAs("RotateRight")] public Binding RotateRight { get; private set; } = new(0.35f, 0.15f, Key.E);
    }
}