using Code.Gameplay.ItemGrids.View;
using UnityEngine;

namespace Code.Gameplay.InventorySystem.View
{
    public sealed class InventoryWindowView : MonoBehaviour, IInventoryWindowView
    {
        [SerializeField] private ItemGridView _gridView;
        [SerializeField] private ItemDragView _dragView;

        public ItemGridView GridView => _gridView;
        public IItemDragView DragView => _dragView;

        public void Show()
        {
            gameObject.SetActive(true);
        }

        public void Hide()
        {
            gameObject.SetActive(false);
        }
    }
}
