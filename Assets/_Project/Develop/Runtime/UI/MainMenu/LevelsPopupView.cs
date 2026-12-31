using DG.Tweening;
using Runtime.UI.Core;
using UnityEngine;
using UnityEngine.UI;

namespace Runtime.UI.MainMenu
{
    public class LevelsPopupView : PopupViewBase
    {
        [field: SerializeField] public Button TetrisButton { get; private set; }
        [field: SerializeField] public Button TetrikaButton { get; private set; }
        [field: SerializeField] public Button TetrikaShrinkButton { get; private set; }
        [field: SerializeField] public Button CloseButton { get; private set; }

        protected override void ModifyHideAnimation(Sequence sequence)
        {
            sequence.Append(GetComponent<CanvasGroup>().DOFade(0, 0.12f));
        }
    }
}
