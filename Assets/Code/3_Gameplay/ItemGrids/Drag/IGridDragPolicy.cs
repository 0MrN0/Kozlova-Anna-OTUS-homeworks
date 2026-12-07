using Code.Gameplay.ItemGrids.Model;
using Code.Gameplay.ItemGrids.View;
using UnityEngine;

namespace Code.Gameplay.ItemGrids.Drag
{
    public interface IGridDragPolicy
    {
        GhostVisualState ValidatePlacement(ItemStack ghost, Vector2Int cell, ItemStack dragSource);

        void PlaceFromDrag(ItemStack ghost, Vector2Int cell, ItemStack dragSource, ItemGrid sourceGrid);
    }
}
