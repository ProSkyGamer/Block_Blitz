using System;
using Runtime.Configs.Gameplay;
using Runtime.Utility.Input;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Runtime.UI.Gameplay.Controls
{
    public class RepeatingButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
    {
        private Button _button;
        private GameplayInputConfig.Binding _binding;
        private Action _action;
        private ButtonRepeat _repeat;
        private int? _pointer;

        public void Initialize(Button button, GameplayInputConfig.Binding binding, Action action)
        {
            _button = button;
            _binding = binding;
            _action = action;
        }

        public void OnPointerDown(PointerEventData data)
        {
            if (data.button != PointerEventData.InputButton.Left || _pointer.HasValue || CanPress() == false)
                return;

            _pointer = data.pointerId;
            _repeat.Poll(_binding, true, true, Time.timeAsDouble);
            _action();
        }

        private void Update()
        {
            if (_pointer.HasValue == false)
                return;

            if (CanPress() == false)
                _pointer = null;
            else if (_repeat.Poll(_binding, false, true, Time.timeAsDouble))
                _action();
        }

        private bool CanPress() => _button.isActiveAndEnabled && _button.IsInteractable();

        public void OnPointerUp(PointerEventData data)
        {
            if (_pointer == data.pointerId)
                _pointer = null;
        }

        public void OnPointerExit(PointerEventData data) => OnPointerUp(data);

        private void OnApplicationFocus(bool focused)
        {
            if (focused == false)
                _pointer = null;
        }

        private void OnDisable() => _pointer = null;
    }
}
