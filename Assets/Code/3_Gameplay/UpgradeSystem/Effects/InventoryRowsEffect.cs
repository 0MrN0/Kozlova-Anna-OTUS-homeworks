using System.Collections.Generic;
using Code.Gameplay.InventorySystem;
using Code.Gameplay.InventorySystem.Model;

namespace Code.Gameplay.UpgradeSystem.Effects
{
    public sealed class InventoryRowsEffect : IUpgradeEffect
    {
        public UpgradeEffectType Type => UpgradeEffectType.AddInventoryRow;

        private readonly InventoryService _inventory;
        private readonly int _baseHeight;

        public InventoryRowsEffect(InventoryService inventory, InventoryConfig config)
        {
            _inventory = inventory;
            _baseHeight = config.GridHeight;
        }

        public void Recalculate(IReadOnlyList<UpgradeContribution> contributions)
        {
            int height = _baseHeight + (int)UpgradeMath.TotalBonus(contributions);
            _inventory.Resize(_inventory.Grid.Width, height);
        }
    }
}
