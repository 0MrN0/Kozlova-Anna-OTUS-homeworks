using Code.Gameplay;
using Code.Gameplay.CraftingSystem;
using Code.Gameplay.InventorySystem;
using Code.Gameplay.InventorySystem.Model;
using Code.Gameplay.ItemGrids.Model;
using Code.Gameplay.LevelField;
using Code.Gameplay.Player;
using Code.Gameplay.Player.View;
using Code.Gameplay.ScoreSystem;
using Code.Gameplay.UpgradeSystem;
using Code.Gameplay.WorldItems;
using Code.Infrastructure.SaveLoad;
using UnityEngine;
using Zenject;

namespace Code.Infrastructure.Installers
{
    public sealed class BattleSceneInstaller : MonoInstaller
    {
        [Header("BattleScene")]
        [SerializeField] private BattleBalanceConfig _balanceConfig;

        [Space]
        [Header("Player")]
        [SerializeField] private PlayerConfig _playerConfig;
        [SerializeField] private PlayerFacade _playerFacade;

        [Header("Upgrades")]
        [SerializeField] private UpgradeCardConfig[] _upgradeCardConfigs;

        [Header("Inventory")]
        [SerializeField] private InventoryConfig _inventoryConfig;
        [SerializeField] private ItemConfig[] _itemConfigs;

        [Header("World Items")]
        [SerializeField] private WorldItemView _worldItemPrefab;
        [SerializeField] private WorldItemsLayoutConfig _worldItemsLayout;

        [Header("Crafting")]
        [SerializeField] private CraftingConfig _craftingConfig;
        [SerializeField] private CraftRecipeConfig[] _craftRecipeConfigs;

        public override void InstallBindings()
        {
            Container.Bind<BattleBalanceConfig>().FromInstance(_balanceConfig).AsSingle();

            GameFieldInstaller.Install(Container);
            PlayerInstaller.Install(Container, _playerConfig, _playerFacade);
            ScoreSystemInstaller.Install(Container);
            UpgradeSystemInstaller.Install(Container, _upgradeCardConfigs);
            InventorySystemInstaller.Install(Container, _inventoryConfig, _itemConfigs);
            WorldItemsInstaller.Install(Container, _worldItemPrefab, _worldItemsLayout);
            CraftingSystemInstaller.Install(Container, _craftingConfig, _craftRecipeConfigs);
            Container.BindInterfacesAndSelfTo<ProgressApplier>().AsSingle().NonLazy();
        }
    }
}
