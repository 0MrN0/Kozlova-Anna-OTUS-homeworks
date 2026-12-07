using System.Collections.Generic;
using Code.Core.UI.Events;
using Code.Gameplay.InventorySystem.Model;
using Code.Gameplay.InventorySystem.View;
using Code.Gameplay.ItemGrids.Model;
using Code.Gameplay.ItemGrids.View;
using Code.Infrastructure.EventBus;
using UnityEngine;

namespace Code.Gameplay.InventorySystem
{
    public sealed class InventoryWindowPresenter
    {
        public bool IsOpen { get; private set; }

        private readonly IInventoryWindowView _view;
        private readonly IEventBus _eventBus;
        private readonly InventoryConfig _config;
        private readonly InventoryService _inventory;
        private readonly ItemGrid _grid;
        private readonly InventoryDragController _drag;

        private readonly Dictionary<int, ItemStack> _stacksById = new();
        private readonly Dictionary<ItemStack, int> _idsByStack = new();
        private int _nextStackId;

        public InventoryWindowPresenter(
            IInventoryWindowView view,
            IEventBus eventBus,
            InventoryConfig config,
            InventoryService inventory)
        {
            _view = view;
            _eventBus = eventBus;
            _config = config;

            _grid = inventory.Grid;
            _inventory = inventory;
            inventory.Changed += OnInventoryChanged;

            _drag = new InventoryDragController(view, eventBus, _grid);
            _drag.RefreshRequested += RefreshStacks;

            _view.StackPressed += OnStackPressed;
            _view.DragTick += _drag.OnDragTick;
            _view.DragReleased += _drag.OnRelease;
            _view.RotatePressed += _drag.OnRotate;
        }

        public void Show()
        {
            if (IsOpen) return;
            IsOpen = true;
            _view.Show(_grid.Width, _grid.Height, _config.CellSize, BuildViewData());
            _eventBus.RaiseEvent(new WindowOpenedEvent());
        }

        public void Hide()
        {
            if (!IsOpen) return;
            _drag.CancelDrag();
            IsOpen = false;
            _view.Hide();
            _eventBus.RaiseEvent(new WindowClosedEvent());
        }

        public void ResizeGrid(int width, int height)
        {
            _inventory.Resize(width, height);
            if (IsOpen)
            {
                _view.Show(_grid.Width, _grid.Height, _config.CellSize, BuildViewData());
            }
        }

        private void OnInventoryChanged()
        {
            if (IsOpen)
            {
                RefreshStacks();
            }
        }

        private void OnStackPressed(int stackId, Vector2 screenPos)
        {
            if (!_stacksById.TryGetValue(stackId, out ItemStack stack)) return;

            _view.SetStackGreyed(stackId, true);
            _drag.BeginDrag(stack, screenPos);
        }

        private void RefreshStacks()
        {
            _view.RefreshStacks(BuildViewData());
        }

        private IReadOnlyList<ItemStackViewData> BuildViewData()
        {
            var data = new List<ItemStackViewData>(_grid.Stacks.Count);
            foreach (ItemStack stack in _grid.Stacks)
            {
                data.Add(ItemStackViewDataFactory.Create(GetOrAddId(stack), stack));
            }

            return data;
        }

        private int GetOrAddId(ItemStack stack)
        {
            if (_idsByStack.TryGetValue(stack, out int id))
            {
                return id;
            }

            id = _nextStackId++;
            _idsByStack[stack] = id;
            _stacksById[id] = stack;
            return id;
        }
    }
}
