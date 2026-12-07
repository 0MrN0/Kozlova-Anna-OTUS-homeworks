using System.Collections.Generic;
using Code.Gameplay.InventorySystem.Model;
using Code.Gameplay.InventorySystem.View;
using Code.Gameplay.ItemGrids.Drag;
using Code.Gameplay.ItemGrids.Model;
using Code.Gameplay.ItemGrids.View;
using Zenject;

namespace Code.Gameplay.InventorySystem
{
    public sealed class InventorySystemInstaller : Installer<InventoryConfig, ItemConfig[], InventorySystemInstaller>
    {
        private readonly InventoryConfig _config;
        private readonly ItemConfig[] _items;

        public InventorySystemInstaller(InventoryConfig config, ItemConfig[] items)
        {
            _config = config;
            _items = items;
        }

        public override void InstallBindings()
        {
            Container.Bind<InventoryConfig>().FromInstance(_config).AsSingle();
            Container.Bind<IReadOnlyList<ItemConfig>>()
                     .To<ItemConfig[]>()
                     .FromInstance(_items)
                     .AsSingle();
            Container.BindInterfacesAndSelfTo<InventoryService>().AsSingle().NonLazy();

            Container.Bind<IInventoryWindowView>()
                     .To<InventoryWindowView>()
                     .FromComponentInHierarchy(includeInactive: true)
                     .AsSingle();
            Container.Bind<IItemDragView>()
                     .FromMethod(ctx => ctx.Container.Resolve<IInventoryWindowView>().DragView)
                     .AsSingle();
            Container.Bind<ItemDragController>().AsSingle();
            Container.BindInterfacesAndSelfTo<InventoryWindowPresenter>().AsSingle().NonLazy();
            Container.BindInterfacesAndSelfTo<InventoryInputController>().AsSingle().NonLazy();
        }
    }
}
