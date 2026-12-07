using Zenject;

namespace Code.Gameplay.ItemGrids.Events
{
    public sealed class ItemGridsEventsInstaller : Installer<ItemGridsEventsInstaller>
    {
        public override void InstallBindings()
        {
            Container.DeclareSignal<ItemDropRequestedEvent>();
        }
    }
}
