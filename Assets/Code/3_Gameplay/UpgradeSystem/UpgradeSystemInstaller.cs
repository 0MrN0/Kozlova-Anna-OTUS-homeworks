using System.Collections.Generic;
using Code.Gameplay.UpgradeSystem.Effects;
using Code.Gameplay.UpgradeSystem.View;
using Zenject;

namespace Code.Gameplay.UpgradeSystem
{
    public sealed class UpgradeSystemInstaller : Installer<UpgradeCardConfig[], UpgradeSystemInstaller>
    {
        private readonly UpgradeCardConfig[] _configs;

        public UpgradeSystemInstaller(UpgradeCardConfig[] configs)
        {
            _configs = configs;
        }

        public override void InstallBindings()
        {
            Container.Bind<IReadOnlyList<UpgradeCardConfig>>()
                     .To<UpgradeCardConfig[]>()
                     .FromInstance(_configs)
                     .AsSingle();

            Container.BindInterfacesAndSelfTo<MoveSpeedEffect>().AsSingle();
            Container.BindInterfacesAndSelfTo<ScoreGainEffect>().AsSingle();
            Container.BindInterfacesAndSelfTo<InventoryRowsEffect>().AsSingle();
            Container.BindInterfacesAndSelfTo<InventoryColumnsEffect>().AsSingle();
            Container.BindInterfacesAndSelfTo<UpgradeService>().AsSingle().NonLazy();

            Container.Bind<IUpgradeWindowView>()
                     .To<UpgradeWindowView>()
                     .FromComponentInHierarchy(includeInactive: true).AsSingle();
            Container.BindInterfacesAndSelfTo<UpgradeWindowPresenter>().AsSingle().NonLazy();
            Container.BindInterfacesAndSelfTo<UpgradeWindowTrigger>().AsSingle().NonLazy();

            Container.Bind<IUpgradeListView>()
                     .To<UpgradeListView>()
                     .FromComponentInHierarchy(includeInactive: true).AsSingle();
            Container.BindInterfacesAndSelfTo<UpgradeListPresenter>().AsSingle().NonLazy();
        }
    }
}
