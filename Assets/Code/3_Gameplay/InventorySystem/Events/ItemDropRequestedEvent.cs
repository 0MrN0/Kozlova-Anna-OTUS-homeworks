using Code.Gameplay.InventorySystem.Model;

namespace Code.Gameplay.InventorySystem.Events
{
    public readonly struct ItemDropRequestedEvent
    {
        public readonly ItemConfig Item;
        public readonly int Count;

        public ItemDropRequestedEvent(ItemConfig item, int count)
        {
            Item = item;
            Count = count;
        }
    }
}
