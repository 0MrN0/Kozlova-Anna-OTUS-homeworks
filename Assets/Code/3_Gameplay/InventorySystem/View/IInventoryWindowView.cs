using Code.Gameplay.ItemGrids.View;

namespace Code.Gameplay.InventorySystem.View
{
    public interface IInventoryWindowView
    {
        ItemGridView GridView { get; }
        IItemDragView DragView { get; }

        void Show();
        void Hide();
    }
}
