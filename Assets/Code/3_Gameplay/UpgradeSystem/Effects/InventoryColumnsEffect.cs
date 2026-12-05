using System.Collections.Generic;
using Code.Gameplay.InventorySystem;
using Code.Gameplay.InventorySystem.Model;

namespace Code.Gameplay.UpgradeSystem.Effects
{
    public sealed class InventoryColumnsEffect : IUpgradeEffect
    {
        public UpgradeEffectType Type => UpgradeEffectType.AddInventoryColumn;

        private readonly InventoryService _inventory;
        private readonly int _baseWidth;

        public InventoryColumnsEffect(InventoryService inventory, InventoryConfig config)
        {
            _inventory = inventory;
            _baseWidth = config.GridWidth;
        }

        public void Recalculate(IReadOnlyList<UpgradeContribution> contributions)
        {
            int width = _baseWidth + (int)UpgradeMath.TotalBonus(contributions);
            _inventory.Resize(width, _inventory.Grid.Height);
        }
    }
}
