using Code.Gameplay.InventorySystem.Model;
using Code.Gameplay.InventorySystem.View;
using Zenject;

namespace Code.Gameplay.InventorySystem
{
    public sealed class InventorySystemInstaller : Installer<InventoryConfig, InventorySystemInstaller>
    {
        private readonly InventoryConfig _config;

        public InventorySystemInstaller(InventoryConfig config)
        {
            _config = config;
        }

        public override void InstallBindings()
        {
            Container.Bind<InventoryConfig>().FromInstance(_config).AsSingle();

            Container.Bind<IInventoryWindowView>()
                     .To<InventoryWindowView>()
                     .FromComponentInHierarchy(includeInactive: true)
                     .AsSingle();
            Container.BindInterfacesAndSelfTo<InventoryWindowPresenter>().AsSingle().NonLazy();
            Container.BindInterfacesAndSelfTo<InventoryInputController>().AsSingle().NonLazy();
        }
    }
}
