#region

using UnityEngine;
using Zenject;

#endregion

namespace Runtime.MainMenu.Infrastructure.EntryPoint
{
    public class MainMenuInstaller : MonoInstaller
    {
        public override void InstallBindings()
        {
            Debug.Log("main menu scene installer created");
        }
    }
}