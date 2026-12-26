#region

using UnityEngine;

#endregion

namespace Runtime.Utility.LoadingScreen
{
    public class DefaultLoadingScreen : MonoBehaviour, ILoadingScreen
    {
        public void Show()
        {
            gameObject.SetActive(true);
        }

        public void Hide()
        {
            gameObject.SetActive(false);
        }
    }
}