using System.Collections.Generic;

namespace Code.Gameplay.InventorySystem.View
{
    public interface IInventoryWindowView
    {
        void Show(IReadOnlyList<ItemStackViewData> stackViewData);
        void Hide();
    }
}