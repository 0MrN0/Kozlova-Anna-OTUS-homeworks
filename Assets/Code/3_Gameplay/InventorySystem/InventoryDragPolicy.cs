using Code.Gameplay.ItemGrids.Drag;
using Code.Gameplay.ItemGrids.Model;
using Code.Gameplay.ItemGrids.View;
using UnityEngine;

namespace Code.Gameplay.InventorySystem
{
    public sealed class InventoryDragPolicy : IGridDragPolicy
    {
        private readonly ItemGrid _grid;

        public InventoryDragPolicy(ItemGrid grid)
        {
            _grid = grid;
        }

        public GhostVisualState ValidatePlacement(ItemStack ghost, Vector2Int cell, ItemStack dragSource)
        {
            if (_grid.CanPlace(ghost.Deltas, cell, dragSource))
            {
                return GhostVisualState.Valid;
            }

            return _grid.FindMergeTarget(ghost.Deltas, cell, ghost.Config.Id, dragSource) != null
                ? GhostVisualState.Valid
                : GhostVisualState.Invalid;
        }

        public void PlaceFromDrag(ItemStack ghost, Vector2Int cell, ItemStack dragSource, ItemGrid sourceGrid)
        {
            if (_grid.CanPlace(ghost.Deltas, cell, dragSource))
            {
                sourceGrid.RemoveStack(dragSource);
                _grid.TryPlace(ghost, cell);
                return;
            }

            ItemStack mergeTarget = _grid.FindMergeTarget(ghost.Deltas, cell, ghost.Config.Id, dragSource);
            if (mergeTarget == null)
            {
                return;
            }

            int remainder = mergeTarget.AddAmount(ghost.Count);
            if (remainder == 0)
            {
                sourceGrid.RemoveStack(dragSource);
            }
            else
            {
                dragSource.SetCount(remainder);
            }
        }
    }
}
