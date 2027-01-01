using Runtime.UI.CommonView;
using Runtime.UI.Core;
using Runtime.UI.Gameplay.Conditions;
using Runtime.UI.Gameplay.Controls;
using UnityEngine;

namespace Runtime.UI.Gameplay.Screen
{
    public class GameplayScreenView : MonoBehaviour, IView
    {
        [field: SerializeField] public DoubleTextView ScoreView { get; private set; }
        [field: SerializeField] public IconTextView RequiredTilesView { get; private set; }
        [field: SerializeField] public IconTextView ForbiddenTilesView { get; private set; }
        [field: SerializeField] public ConditionTabsView ConditionTabs { get; private set; }
        [field: SerializeField] public GridDisplayView BoardView { get; private set; }
        [field: SerializeField] public TimerView TimerView { get; private set; }
        [field: SerializeField] public GridView NextFigureView { get; private set; }
        [field: SerializeField] public TetrisControlsView ControlsView { get; private set; }
    }
}
