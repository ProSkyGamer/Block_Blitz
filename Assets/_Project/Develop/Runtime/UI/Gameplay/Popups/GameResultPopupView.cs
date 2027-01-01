using DG.Tweening;
using Runtime.UI.Core;
using UnityEngine;
using UnityEngine.UI;

namespace Runtime.UI.Gameplay.Popups
{
    public class GameResultPopupView : PopupViewBase
    {
        [field: SerializeField] public Button RestartButton { get; private set; }
        [field: SerializeField] public Button MainMenuButton { get; private set; }

        protected override void ModifyHideAnimation(Sequence sequence)
        {
            sequence.Append(GetComponent<CanvasGroup>().DOFade(0, 0.12f));
        }
    }
}
