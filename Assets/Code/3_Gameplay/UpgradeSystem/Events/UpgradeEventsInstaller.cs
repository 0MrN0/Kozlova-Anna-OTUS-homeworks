using Zenject;

namespace Code.Gameplay.UpgradeSystem.Events
{
    public sealed class UpgradeEventsInstaller : Installer<UpgradeEventsInstaller>
    {
        public override void InstallBindings()
        {
            Container.DeclareSignal<UpgradeChangedEvent>();
        }
    }
}
