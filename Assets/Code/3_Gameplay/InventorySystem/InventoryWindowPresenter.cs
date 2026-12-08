using System;
using System.Collections.Generic;
using Code.Core.UI.Events;
using Code.Gameplay.InventorySystem.Model;
using Code.Gameplay.InventorySystem.View;
using Code.Gameplay.ItemGrids.Drag;
using Code.Gameplay.ItemGrids.Model;
using Code.Gameplay.ItemGrids.View;
using Code.Infrastructure.EventBus;
using UnityEngine;

namespace Code.Gameplay.InventorySystem
{
    public sealed class InventoryWindowPresenter
    {
        public event Action Opened;
        public event Action Closed;
        public event Action<ItemStack> StackDoubleClicked;

        public bool IsOpen { get; private set; }

        private readonly IInventoryWindowView _view;
        private readonly IEventBus _eventBus;
        private readonly InventoryConfig _config;
        private readonly InventoryService _inventory;
        private readonly ItemGrid _grid;
        private readonly ItemGridView _gridView;
        private readonly ItemDragController _drag;

        private readonly Dictionary<int, ItemStack> _stacksById = new();
        private readonly Dictionary<ItemStack, int> _idsByStack = new();
        private int _nextStackId;

        public InventoryWindowPresenter(
            IInventoryWindowView view,
            IEventBus eventBus,
            InventoryConfig config,
            InventoryService inventory,
            ItemDragController drag)
        {
            _view = view;
            _eventBus = eventBus;
            _config = config;
            _drag = drag;

            _grid = inventory.Grid;
            _inventory = inventory;
            inventory.Changed += OnInventoryChanged;

            _gridView = view.GridView;
            _gridView.StackPressed += OnStackPressed;
            _gridView.StackDoubleClicked += OnStackDoubleClicked;

            _drag.Register(_grid, _gridView, new InventoryDragPolicy(_grid));
            _drag.RefreshRequested += RefreshStacks;
            _drag.DragStarted += OnDragStarted;
        }

        public void Show()
        {
            if (IsOpen) return;
            IsOpen = true;
            _gridView.Setup(_grid.Width, _grid.Height, _config.CellSize);
            RefreshStacks();
            _view.Show();
            _eventBus.RaiseEvent(new WindowOpenedEvent());
            Opened?.Invoke();
        }

        public void Hide()
        {
            if (!IsOpen) return;
            _drag.CancelDrag();
            IsOpen = false;
            _view.Hide();
            _eventBus.RaiseEvent(new WindowClosedEvent());
            Closed?.Invoke();
        }

        public void ResizeGrid(int width, int height)
        {
            _inventory.Resize(width, height);
            if (IsOpen)
            {
                _gridView.Setup(_grid.Width, _grid.Height, _config.CellSize);
                RefreshStacks();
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

            _drag.BeginDrag(stack, screenPos);
        }

        private void OnStackDoubleClicked(int stackId)
        {
            if (_stacksById.TryGetValue(stackId, out ItemStack stack))
            {
                StackDoubleClicked?.Invoke(stack);
            }
        }

        private void OnDragStarted(ItemStack stack)
        {
            _gridView.SetStackGreyed(GetOrAddId(stack), true);
        }

        private void RefreshStacks()
        {
            if (!IsOpen) return;

            _gridView.RefreshStacks(BuildViewData());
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
