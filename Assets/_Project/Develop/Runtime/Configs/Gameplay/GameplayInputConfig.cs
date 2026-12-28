using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Runtime.Configs.Gameplay
{
    [CreateAssetMenu(fileName = "GameplayInputConfig", menuName = "Configs/Gameplay/Input")]
    public sealed class GameplayInputConfig : ScriptableObject
    {
        [Serializable]
        public sealed class Binding
        {
            public Key[] Keys;
            public bool EnableRepeat = true;
            [Min(0), Tooltip("Seconds before the first repeat.")] public float InitialDelay;
            [Min(0.01f), Tooltip("Seconds between subsequent repeats.")] public float RepeatInterval;

            public Binding(float initialDelay, float repeatInterval, params Key[] keys)
            {
                Keys = keys;
                InitialDelay = initialDelay;
                RepeatInterval = repeatInterval;
            }
        }

        public Binding MoveLeft = new(0.25f, 0.08f, Key.A, Key.LeftArrow);
        public Binding MoveRight = new(0.25f, 0.08f, Key.D, Key.RightArrow);
        public Binding MoveDown = new(0.15f, 0.05f, Key.S, Key.DownArrow);
        public Binding Drop = new(0.6f, 0.4f, Key.Space);
        public Binding RotateLeft = new(0.35f, 0.15f, Key.Q);
        public Binding RotateRight = new(0.35f, 0.15f, Key.E);
    }
}
