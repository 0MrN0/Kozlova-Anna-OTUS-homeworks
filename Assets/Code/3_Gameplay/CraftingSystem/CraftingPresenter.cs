using System.Collections.Generic;
using Code.Gameplay.CraftingSystem.View;
using Code.Gameplay.InventorySystem;
using Code.Gameplay.ItemGrids.Drag;
using Code.Gameplay.ItemGrids.Model;
using Code.Gameplay.ItemGrids.View;
using UnityEngine;

namespace Code.Gameplay.CraftingSystem
{
    public sealed class CraftingPresenter
    {
        private readonly ICraftingView _view;
        private readonly CraftingService _crafting;
        private readonly CraftingConfig _config;
        private readonly ItemGrid _grid;
        private readonly ItemGridView _gridView;
        private readonly ItemDragController _drag;

        private readonly Dictionary<int, ItemStack> _stacksById = new();
        private readonly Dictionary<ItemStack, int> _idsByStack = new();
        private int _nextStackId;
        private bool _windowOpen;

        public CraftingPresenter(
            ICraftingView view,
            CraftingService crafting,
            CraftingConfig config,
            InventoryWindowPresenter inventoryPresenter,
            ItemDragController drag)
        {
            _view = view;
            _crafting = crafting;
            _config = config;
            _grid = crafting.Grid;

            _gridView = view.GridView;
            _gridView.StackPressed += OnStackPressed;
            _gridView.StackDoubleClicked += OnCraftStackDoubleClicked;

            inventoryPresenter.Opened += OnWindowOpened;
            inventoryPresenter.Closed += () => _windowOpen = false;
            inventoryPresenter.StackDoubleClicked += stack =>
                _crafting.TryAcceptItem(stack);

            _drag = drag;
            _crafting.Changed += Refresh;
            _crafting.RecipeDiscovered += _ => RefreshRecipes();
            _drag.RefreshRequested += Refresh;
            _drag.DragStarted += OnDragStarted;
            _drag.Register(_grid, _gridView, new CraftingDragPolicy(_grid));

            _view.CraftPressed += OnCraftPressed;

            RefreshButton();
        }

        private void OnWindowOpened()
        {
            _windowOpen = true;
            _gridView.Setup(_grid.Width, _grid.Height, _config.CellSize);
            Refresh();
            RefreshRecipes();
        }

        private void OnStackPressed(int stackId, Vector2 screenPos)
        {
            if (_stacksById.TryGetValue(stackId, out ItemStack stack))
            {
                _drag.BeginDrag(stack, screenPos);
            }
        }

        private void OnDragStarted(ItemStack stack)
        {
            if (_idsByStack.TryGetValue(stack, out int id))
            {
                _gridView.SetStackGreyed(id, true);
            }
        }

        private void OnCraftStackDoubleClicked(int stackId)
        {
            if (_stacksById.TryGetValue(stackId, out ItemStack stack))
            {
                _crafting.ReturnToInventory(stack);
            }
        }

        private void OnCraftPressed()
        {
            if (!_crafting.TryCraft())
            {
                _view.FlashCraftButton();
            }
        }

        private void Refresh()
        {
            if (_windowOpen)
            {
                _gridView.RefreshStacks(BuildViewData());
            }

            RefreshButton();
        }

        private void RefreshButton()
        {
            _view.SetCraftInteractable(_crafting.HasEnoughForCraft);
        }

        private void RefreshRecipes()
        {
            var data = new List<CraftRecipeViewData>();
            foreach (CraftRecipeConfig recipe in _crafting.GetDiscoveredRecipes())
            {
                data.Add(CraftRecipeViewData.FromConfig(recipe));
            }

            _view.SetRecipes(data);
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
