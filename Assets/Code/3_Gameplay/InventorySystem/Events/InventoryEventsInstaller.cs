using Zenject;

namespace Code.Gameplay.InventorySystem.Events
{
    public sealed class InventoryEventsInstaller : Installer<InventoryEventsInstaller>
    {
        public override void InstallBindings()
        {
            Container.DeclareSignal<ItemDropRequestedEvent>();
        }
    }
}
