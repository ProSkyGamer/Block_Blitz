using Runtime.UI.CommonView;
using Runtime.UI.Core;
using UnityEngine;

namespace Runtime.UI.Gameplay
{
    public class GameplayScreenView : MonoBehaviour, IView
    {
        [field: SerializeField] public DoubleTextView ScoreView { get; private set; }
        [field: SerializeField] public GridDisplayView BoardView { get; private set; }
        [field: SerializeField] public TimerView TimerView { get; private set; }
        [field: SerializeField] public GridView NextFigureView { get; private set; }
        [field: SerializeField] public TetrisControlsView ControlsView { get; private set; }
    }
}
