using Code.Gameplay.ItemGrids.Model;

namespace Code.Gameplay.ItemGrids.Events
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
