using Runtime.Configs.Gameplay;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Runtime.Utility.Input
{
    public class KeyboardMouseInput : IInput
    {
        private readonly GameplayInputConfig _config;
        private ButtonRepeat _moveLeft;
        private ButtonRepeat _moveRight;
        private ButtonRepeat _moveDown;
        private ButtonRepeat _drop;
        private ButtonRepeat _rotateLeft;
        private ButtonRepeat _rotateRight;

        public KeyboardMouseInput(GameplayInputConfig config)
        {
            _config = config;
        }

        public bool MoveLeft => Read(_config.MoveLeft, ref _moveLeft);
        public bool MoveRight => Read(_config.MoveRight, ref _moveRight);
        public bool MoveDown => Read(_config.MoveDown, ref _moveDown);
        public bool Drop => Read(_config.Drop, ref _drop);
        public bool RotateLeft => Read(_config.RotateLeft, ref _rotateLeft);
        public bool RotateRight => Read(_config.RotateRight, ref _rotateRight);

        private static bool Read(GameplayInputConfig.Binding binding, ref ButtonRepeat repeat)
        {
            Keyboard keyboard = Keyboard.current;
            bool pressed = false;
            bool held = false;

            if (keyboard != null && binding.Keys != null)
            {
                foreach (Key code in binding.Keys)
                {
                    if (code == Key.None)
                        continue;

                    var key = keyboard[code];
                    if (key == null)
                        continue;

                    // A second key must not restart an existing hold.
                    if (key.isPressed && !key.wasPressedThisFrame)
                        return repeat.Poll(binding, false, true, Time.timeAsDouble);

                    pressed |= key.wasPressedThisFrame;
                    held |= key.isPressed;
                }
            }

            return repeat.Poll(binding, pressed, held, Time.timeAsDouble);
        }
    }
}
