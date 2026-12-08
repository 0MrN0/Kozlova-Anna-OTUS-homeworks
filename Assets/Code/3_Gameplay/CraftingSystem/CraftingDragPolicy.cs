using Code.Gameplay.ItemGrids.Drag;
using Code.Gameplay.ItemGrids.Model;
using Code.Gameplay.ItemGrids.View;
using UnityEngine;

namespace Code.Gameplay.CraftingSystem
{
    public sealed class CraftingDragPolicy : IGridDragPolicy
    {
        private readonly ItemGrid _grid;

        public CraftingDragPolicy(ItemGrid grid)
        {
            _grid = grid;
        }

        public GhostVisualState ValidatePlacement(ItemStack ghost, Vector2Int cell, ItemStack dragSource)
        {
            return _grid.CanPlace(ghost.Deltas, cell, dragSource)
                ? GhostVisualState.Valid
                : GhostVisualState.Invalid;
        }

        public void PlaceFromDrag(ItemStack ghost, Vector2Int cell, ItemStack dragSource, ItemGrid sourceGrid)
        {
            var placed = new ItemStack(ghost.Config, 1);
            placed.SetShape(ghost.Deltas, ghost.RotationIndex);
            if (!_grid.TryPlace(placed, cell))
            {
                return;
            }

            if (dragSource.Count <= 1)
            {
                sourceGrid.RemoveStack(dragSource);
            }
            else
            {
                dragSource.SetCount(dragSource.Count - 1);
            }
        }
    }
}
