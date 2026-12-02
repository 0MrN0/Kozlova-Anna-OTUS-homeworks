using Zenject;

namespace Code.Core.UI.Events
{
    public sealed class UiEventsInstaller : Installer<UiEventsInstaller>
    {
        public override void InstallBindings()
        {
            Container.DeclareSignal<WindowOpenedEvent>();
            Container.DeclareSignal<WindowClosedEvent>();
        }
    }
}