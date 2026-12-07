using System;
using Code.Gameplay.InventorySystem.Events;
using Code.Gameplay.InventorySystem.View;
using Code.Gameplay.ItemGrids.Model;
using Code.Gameplay.ItemGrids.View;
using Code.Infrastructure.EventBus;
using UnityEngine;

namespace Code.Gameplay.InventorySystem
{
    public sealed class InventoryDragController
    {
        public event Action RefreshRequested;

        private readonly IInventoryWindowView _view;
        private readonly IEventBus _eventBus;
        private readonly ItemGrid _grid;

        private ItemStack _original;
        private ItemStack _ghost;
        private bool _dragActive;
        private Vector2Int? _lastCell;

        public InventoryDragController(
            IInventoryWindowView view,
            IEventBus eventBus,
            ItemGrid grid)
        {
            _view = view;
            _eventBus = eventBus;
            _grid = grid;
        }

        public void BeginDrag(ItemStack stack, Vector2 screenPos)
        {
            _original = stack;
            _ghost = ItemStack.CreateGhost(stack);
            _dragActive = true;

            _view.SetGhost(ItemStackViewDataFactory.Create(-1, _ghost), screenPos);
            OnDragTick(screenPos);
        }

        public void OnDragTick(Vector2 screenPos)
        {
            if (!_dragActive) return;

            _view.SetGhostPosition(screenPos);
            if (!_view.TryScreenToCell(screenPos, out Vector2Int cell))
            {
                _lastCell = null;
                _view.SetGhostState(GhostVisualState.Outside);
                return;
            }

            _lastCell = cell;
            _view.SetGhostState(Validate(cell));
        }

        public void OnRotate()
        {
            if (!_dragActive) return;

            _ghost.Rotate();
            _view.SetGhostData(ItemStackViewDataFactory.Create(-1, _ghost));
            if (_lastCell.HasValue)
            {
                _view.SetGhostState(Validate(_lastCell.Value));
            }
        }

        public void OnRelease(Vector2 screenPos)
        {
            if (!_dragActive) return;

            if (!_view.TryScreenToCell(screenPos, out Vector2Int cell))
            {
                _eventBus.RaiseEvent(new ItemDropRequestedEvent(_original.Config, _original.Count));
                _grid.RemoveStack(_original);
                EndDrag();
                return;
            }

            if (_grid.CanPlace(_ghost.Deltas, cell, _original))
            {
                _grid.RemoveStack(_original);
                _grid.TryPlace(_ghost, cell);
                EndDrag();
                return;
            }

            ItemStack mergeTarget =
                _grid.FindMergeTarget(_ghost.Deltas, cell, _ghost.Config.Id, _original);
            if (mergeTarget != null)
            {
                int remainder = mergeTarget.AddAmount(_ghost.Count);
                _grid.RemoveStack(_original);
                if (remainder == 0)
                {
                    EndDrag();
                    return;
                }

                _ghost.SetCount(remainder);
                _original = null;
                _view.ClearGhost();
                RefreshRequested?.Invoke();
                _view.SetGhost(ItemStackViewDataFactory.Create(-1, _ghost), screenPos);
                OnDragTick(screenPos);
                return;
            }

            CancelDrag();
        }

        public void CancelDrag()
        {
            if (!_dragActive) return;

            _dragActive = false;
            _original = null;
            _ghost = null;
            _view.ClearGhost();
            RefreshRequested?.Invoke();
        }

        private void EndDrag()
        {
            _dragActive = false;
            _original = null;
            _ghost = null;
            _view.ClearGhost();
            RefreshRequested?.Invoke();
        }

        private GhostVisualState Validate(Vector2Int cell)
        {
            if (_grid.CanPlace(_ghost.Deltas, cell, _original))
            {
                return GhostVisualState.Valid;
            }

            return _grid.FindMergeTarget(_ghost.Deltas, cell, _ghost.Config.Id, _original) != null
                ? GhostVisualState.Valid
                : GhostVisualState.Invalid;
        }
    }
}
