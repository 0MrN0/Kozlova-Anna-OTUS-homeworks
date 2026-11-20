using Code.Gameplay;
using Code.Gameplay.Flower;
using Code.Gameplay.LevelField;
using Code.Gameplay.Player;
using Code.Gameplay.Player.View;
using Code.Gameplay.ScoreSystem;
using Code.Gameplay.UpgradeSystem;
using Code.Infrastructure.SaveLoad;
using UnityEngine;
using Zenject;

namespace Code.Infrastructure.Installers
{
    public sealed class BattleSceneInstaller : MonoInstaller
    {
        [SerializeField] private PlayerConfig _config;
        [SerializeField] private PlayerFacade _playerPrefab;
        [SerializeField] private FlowerConfig[] _flowerConfigs;
        [SerializeField] private UpgradeCardConfig[] _cardConfigs;
        [SerializeField] private BattleBalanceConfig _balanceConfig;

        public override void InstallBindings()
        {
            Container.Bind<BattleBalanceConfig>().FromInstance(_balanceConfig).AsSingle();

            GameFieldInstaller.Install(Container);
            PlayerInstaller.Install(Container, _config, _playerPrefab);
            ScoreSystemInstaller.Install(Container);
            FlowerInstaller.Install(Container, _flowerConfigs);
            UpgradeSystemInstaller.Install(Container, _cardConfigs);
            Container.BindInterfacesAndSelfTo<ProgressApplier>().AsSingle().NonLazy();
        }
    }
}
