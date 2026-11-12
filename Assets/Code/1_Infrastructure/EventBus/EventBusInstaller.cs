using Zenject;

namespace Code.Infrastructure.EventBus
{
    public sealed class EventBusInstaller : Installer<EventBusInstaller>
    {
        public override void InstallBindings()
        {
            SignalBusInstaller.Install(Container);
            Container.Bind<IEventBus>().To<ZenjectEventBus>().AsSingle();
        }
    }
}