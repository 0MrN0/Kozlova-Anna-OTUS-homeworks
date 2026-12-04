using Zenject;

namespace Code.Gameplay.WorldItems
{
    public sealed class WorldItemsInstaller : Installer<WorldItemView, WorldItemsInstaller>
    {
        private readonly WorldItemView _prefab;

        public WorldItemsInstaller(WorldItemView prefab)
        {
            _prefab = prefab;
        }

        public override void InstallBindings()
        {
            Container.Bind<WorldItemView>().FromInstance(_prefab).AsSingle();
            Container.BindInterfacesAndSelfTo<WorldItemSpawner>().AsSingle().NonLazy();
            Container.BindInterfacesAndSelfTo<ItemPickupController>().AsSingle().NonLazy();
        }
    }
}
