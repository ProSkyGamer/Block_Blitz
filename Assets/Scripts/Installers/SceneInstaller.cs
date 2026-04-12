#region

using UnityEngine;
using Zenject;

#endregion

public class SceneInstaller : MonoInstaller
{
    [SerializeField] private TetrisBoardBasic _tetrisBoardBasic;

    public override void InstallBindings()
    {
        Container.Bind<TetrisBoardBasic>().FromInstance(_tetrisBoardBasic).AsSingle();
        Container.BindInterfacesAndSelfTo<TetrisInputHandler>().AsSingle();
    }
}