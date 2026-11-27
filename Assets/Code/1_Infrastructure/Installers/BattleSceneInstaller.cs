using Code.Gameplay;
using Code.Gameplay.Flower;
using Code.Gameplay.LevelField;
using Code.Gameplay.Player;
using Code.Gameplay.Player.View;
using Code.Gameplay.ScoreSystem;
using Code.Gameplay.UpgradeSystem;
using Code.Infrastructure.DebugServices;
using Code.Infrastructure.SaveLoad;
using UnityEngine;
using Zenject;

namespace Code.Infrastructure.Installers
{
    public sealed class BattleSceneInstaller : MonoInstaller
    {
        [Header("BattleScene")]
        [SerializeField] private DebugContainer _debugObjectsContainer;
        [SerializeField] private BattleBalanceConfig _balanceConfig;

        [Space]
        [Header("Player")]
        [SerializeField] private PlayerConfig _playerConfig;
        [SerializeField] private PlayerFacade _playerFacade;

        [Header("Flowers")]
        [SerializeField] private FlowerConfig[] _flowerConfigs;

        [Header("Upgrades")]
        [SerializeField] private UpgradeCardConfig[] _upgradeCardConfigs;

        public override void InstallBindings()
        {
            Container.Bind<DebugContainer>().FromInstance(_debugObjectsContainer).AsSingle();
            Container.Bind<BattleBalanceConfig>().FromInstance(_balanceConfig).AsSingle();

            GameFieldInstaller.Install(Container);
            PlayerInstaller.Install(Container, _playerConfig, _playerFacade);
            ScoreSystemInstaller.Install(Container);
            FlowerInstaller.Install(Container, _flowerConfigs);
            UpgradeSystemInstaller.Install(Container, _upgradeCardConfigs);
            Container.BindInterfacesAndSelfTo<ProgressApplier>().AsSingle().NonLazy();
        }
    }
}
