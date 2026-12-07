using System;
using System.Collections.Generic;
using System.Linq;
using Code.Gameplay.ItemGrids.Events;
using Code.Gameplay.ItemGrids.Model;
using Code.Gameplay.ItemGrids.View;
using Code.Infrastructure.EventBus;
using UnityEngine;

namespace Code.Gameplay.ItemGrids.Drag
{
    public sealed class ItemDragController
    {
        private const float DragStartThresholdPixels = 10f;

        public event Action RefreshRequested;
        public event Action<ItemStack> DragStarted;

        private sealed class Registration
        {
            public ItemGrid Grid;
            public ItemGridView View;
            public IGridDragPolicy Policy;
        }

        private readonly IItemDragView _dragView;
        private readonly IEventBus _eventBus;
        private readonly List<Registration> _registrations = new();

        private Registration _source;
        private ItemStack _original;
        private ItemStack _ghost;
        private Vector2 _pressPosition;
        private bool _pending;
        private bool _dragActive;
        private Registration _lastTarget;
        private Vector2Int _lastCell;

        public ItemDragController(IItemDragView dragView, IEventBus eventBus)
        {
            _dragView = dragView;
            _eventBus = eventBus;
            _dragView.DragTick += OnDragTick;
            _dragView.DragReleased += OnRelease;
            _dragView.RotatePressed += OnRotate;
        }

        public void Register(ItemGrid grid, ItemGridView view, IGridDragPolicy policy)
        {
            _registrations.Add(new Registration { Grid = grid, View = view, Policy = policy });
        }

        public void BeginDrag(ItemStack stack, Vector2 screenPos)
        {
            if (_pending || _dragActive)
            {
                return;
            }

            _source = FindByStack(stack);
            if (_source == null)
            {
                return;
            }

            _original = stack;
            _pressPosition = screenPos;
            _pending = true;
            _dragView.BeginTracking();
        }

        public void CancelDrag()
        {
            if (!_pending && !_dragActive)
            {
                return;
            }

            EndDrag();
        }

        private void OnDragTick(Vector2 screenPos)
        {
            if (_pending)
            {
                if (Vector2.Distance(screenPos, _pressPosition) < DragStartThresholdPixels)
                {
                    return;
                }

                _pending = false;
                _dragActive = true;
                _ghost = ItemStack.CreateGhost(_original);
                _dragView.SetGhost(
                    ItemStackViewDataFactory.Create(-1, _ghost), _source.View.CellSize, screenPos);
                DragStarted?.Invoke(_original);
            }

            if (!_dragActive)
            {
                return;
            }

            _dragView.SetGhostPosition(screenPos);
            if (!TryHit(screenPos, out Registration target, out Vector2Int cell))
            {
                _lastTarget = null;
                _dragView.SetGhostState(GhostVisualState.Outside);
                return;
            }

            _lastTarget = target;
            _lastCell = cell;
            _dragView.SetGhostState(target.Policy.ValidatePlacement(_ghost, cell, _original));
        }

        private void OnRotate()
        {
            if (!_dragActive)
            {
                return;
            }

            _ghost.Rotate();
            _dragView.SetGhostData(ItemStackViewDataFactory.Create(-1, _ghost));
            if (_lastTarget != null)
            {
                _dragView.SetGhostState(_lastTarget.Policy.ValidatePlacement(_ghost, _lastCell, _original));
            }
        }

        private void OnRelease(Vector2 screenPos)
        {
            if (_pending)
            {
                ResetState();
                return;
            }

            if (!_dragActive)
            {
                return;
            }

            if (!TryHit(screenPos, out Registration target, out Vector2Int cell))
            {
                _eventBus.RaiseEvent(new ItemDropRequestedEvent(_original.Config, _original.Count));
                _source.Grid.RemoveStack(_original);
            }
            else if (target.Policy.ValidatePlacement(_ghost, cell, _original) == GhostVisualState.Valid)
            {
                target.Policy.PlaceFromDrag(_ghost, cell, _original, _source.Grid);
            }

            EndDrag();
        }

        private void EndDrag()
        {
            ResetState();
            RefreshRequested?.Invoke();
        }

        private void ResetState()
        {
            _pending = false;
            _dragActive = false;
            _source = null;
            _original = null;
            _ghost = null;
            _lastTarget = null;
            _dragView.ClearGhost();
            _dragView.EndTracking();
        }

        private Registration FindByStack(ItemStack stack)
        {
            foreach (Registration registration in _registrations)
            {
                if (registration.Grid.Stacks.Contains(stack))
                {
                    return registration;
                }
            }

            return null;
        }

        private bool TryHit(Vector2 screenPos, out Registration hit, out Vector2Int cell)
        {
            foreach (Registration registration in _registrations)
            {
                if (registration.View.isActiveAndEnabled &&
                    registration.View.TryScreenToCell(screenPos, out cell))
                {
                    hit = registration;
                    return true;
                }
            }

            hit = null;
            cell = default;
            return false;
        }
    }
}
