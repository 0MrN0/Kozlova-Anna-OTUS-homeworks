using UnityEngine;

namespace Code.Gameplay.InventorySystem.View
{
    public struct ItemStackViewData
    {
        public int Id;
        public int Count;
        public Vector2Int AnchorCell;
        public ItemCellViewData[] Cells;
        public int RotationQuarterTurns;
    }

    public struct ItemCellViewData
    {
        public Vector2Int Delta;
        public Sprite Sprite;
    }
}
