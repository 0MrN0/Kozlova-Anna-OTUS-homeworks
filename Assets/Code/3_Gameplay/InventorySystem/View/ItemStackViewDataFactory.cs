using Code.Gameplay.InventorySystem.Model;

namespace Code.Gameplay.InventorySystem.View
{
    public static class ItemStackViewDataFactory
    {
        public static ItemStackViewData Create(int id, ItemStack stack)
        {
            var cells = new ItemCellViewData[stack.Cells.Count];
            for (int i = 0; i < stack.Cells.Count; i++)
            {
                cells[i] = new ItemCellViewData
                {
                    Delta = stack.Cells[i].Delta,
                    Sprite = stack.Cells[i].Sprite,
                };
            }

            return new ItemStackViewData
            {
                Id = id,
                Count = stack.Count,
                AnchorCell = stack.AnchorPosition,
                Cells = cells,
                RotationQuarterTurns = stack.RotationIndex,
            };
        }
    }
}
