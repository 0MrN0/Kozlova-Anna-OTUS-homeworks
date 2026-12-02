using Code.Gameplay.InventorySystem.View;
using Zenject;

namespace Code.Gameplay.InventorySystem
{
    public sealed class InventorySystemInstaller : Installer<InventorySystemInstaller>
    {
        public override void InstallBindings()
        {
            Container.Bind<IInventoryWindowView>()
                     .To<InventoryWindowView>()
                     .FromComponentInHierarchy(includeInactive: true)
                     .AsSingle();
            Container.BindInterfacesAndSelfTo<InventoryWindowPresenter>().AsSingle();
        }
    }
}