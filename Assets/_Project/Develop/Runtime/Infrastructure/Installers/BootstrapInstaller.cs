#region

using Runtime.Infrastructure.EntryPoint;
using Zenject;

#endregion

namespace Runtime.Infrastructure.Installers
{
    public class BootstrapInstaller : MonoInstaller
    {
        public override void InstallBindings()
        {
            Container.BindInterfacesTo<GameBootstrapper>().AsSingle();
        }
    }
}
