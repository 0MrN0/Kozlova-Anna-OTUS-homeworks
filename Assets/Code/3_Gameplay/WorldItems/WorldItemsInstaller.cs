using Zenject;

namespace Code.Gameplay.WorldItems
{
    public sealed class WorldItemsInstaller : Installer<WorldItemView, WorldItemsLayoutConfig, WorldItemsInstaller>
    {
        private readonly WorldItemView _prefab;
        private readonly WorldItemsLayoutConfig _layout;

        public WorldItemsInstaller(WorldItemView prefab, WorldItemsLayoutConfig layout)
        {
            _prefab = prefab;
            _layout = layout;
        }

        public override void InstallBindings()
        {
            Container.Bind<WorldItemView>().FromInstance(_prefab).AsSingle();
            Container.Bind<WorldItemsLayoutConfig>().FromInstance(_layout).AsSingle();
            Container.BindInterfacesAndSelfTo<WorldItemSpawner>().AsSingle().NonLazy();
            Container.BindInterfacesAndSelfTo<ItemPickupController>().AsSingle().NonLazy();
        }
    }
}
