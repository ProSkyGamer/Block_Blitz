using Runtime.UI.Core;
using UnityEngine;
using UnityEngine.UI;

namespace Runtime.UI.MainMenu
{
    public class MainMenuScreenView : MonoBehaviour, IView
    {
        [field: SerializeField] public Button LevelsButton { get; private set; }
    }
}
