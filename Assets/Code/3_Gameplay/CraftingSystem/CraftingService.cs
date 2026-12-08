using System;
using System.Collections.Generic;
using System.Linq;
using Code.Core.Contracts;
using Code.Core.Data;
using Code.Gameplay.InventorySystem;
using Code.Gameplay.ItemGrids.Events;
using Code.Gameplay.ItemGrids.Model;
using Code.Infrastructure.EventBus;
using Code.Infrastructure.SaveLoad;
using UnityEngine;

namespace Code.Gameplay.CraftingSystem
{
    public sealed class CraftingService : ISaveLoad, ISavePrepare, IDisposable
    {
        public event Action Changed;
        public event Action<CraftRecipeConfig> RecipeDiscovered;

        public ItemGrid Grid { get; }

        private readonly IReadOnlyList<CraftRecipeConfig> _recipes;
        private readonly InventoryService _inventory;
        private readonly IEventBus _eventBus;
        private readonly ISaveLoadAggregate _saveLoadAggregate;
        private readonly HashSet<CraftRecipeId> _discoveredIds = new();

        public CraftingService(
            CraftingConfig config,
            IReadOnlyList<CraftRecipeConfig> recipes,
            InventoryService inventory,
            IEventBus eventBus,
            ISaveLoadAggregate saveLoadAggregate)
        {
            Grid = new ItemGrid(config.GridWidth, config.GridHeight);
            _recipes = recipes;
            _inventory = inventory;
            _eventBus = eventBus;
            _saveLoadAggregate = saveLoadAggregate;

            _saveLoadAggregate.Register(this);
        }

        public void Dispose()
        {
            _saveLoadAggregate.Unregister(this);
        }

        public void BeforeSave()
        {
            ReturnContentsToInventory();
        }

        public bool HasEnoughForCraft => Grid.Stacks.Count >= 2;

        public void NotifyChanged()
        {
            Changed?.Invoke();
        }

        public IReadOnlyList<CraftRecipeConfig> GetDiscoveredRecipes()
        {
            return _recipes.Where(r => _discoveredIds.Contains(r.Id)).ToList();
        }

        public bool TryAcceptItem(ItemStack source)
        {
            if (!Grid.TryFindPlace(source.Config, out Vector2Int anchor, out List<Vector2Int> shape,
                                   out int rotationIndex))
            {
                return false;
            }

            var placed = new ItemStack(source.Config, 1);
            placed.SetShape(shape, rotationIndex);
            Grid.TryPlace(placed, anchor);

            _inventory.RemoveOne(source);

            Changed?.Invoke();
            return true;
        }

        public void ReturnToInventory(ItemStack stack)
        {
            for (int i = 0; i < stack.Count; i++)
            {
                if (!_inventory.TryAddItem(stack.Config.Id))
                {
                    return;
                }
            }

            Grid.RemoveStack(stack);
            Changed?.Invoke();
        }

        public bool TryCraft()
        {
            CraftRecipeConfig recipe = FindMatchingRecipe();
            if (recipe == null)
            {
                ReturnContentsToInventory();
                return false;
            }

            Grid.Clear();
            Discover(recipe);
            if (!_inventory.TryAddItem(recipe.Result.Id))
            {
                _eventBus.RaiseEvent(new ItemDropRequestedEvent(recipe.Result, 1));
            }

            Changed?.Invoke();
            return true;
        }

        public void Save(PlayerProgress progress)
        {
            progress.DiscoveredRecipes.Clear();
            progress.DiscoveredRecipes.AddRange(_discoveredIds);
        }

        public void Load(PlayerProgress progress)
        {
            _discoveredIds.Clear();
            foreach (CraftRecipeId id in progress.DiscoveredRecipes)
            {
                if (_recipes.Any(r => r.Id == id))
                {
                    _discoveredIds.Add(id);
                }
                else
                {
                    Debug.LogWarning($"Unknown {nameof(CraftRecipeConfig)} id '{id}' in progress.");
                }
            }
        }

        private CraftRecipeConfig FindMatchingRecipe()
        {
            var contents = new Dictionary<ItemId, int>();
            foreach (ItemStack stack in Grid.Stacks)
            {
                contents[stack.Config.Id] = contents.GetValueOrDefault(stack.Config.Id) + stack.Count;
            }

            foreach (CraftRecipeConfig recipe in _recipes)
            {
                if (recipe.Result == null || recipe.Ingredients == null)
                {
                    continue;
                }

                var needed = new Dictionary<ItemId, int>();
                foreach (ItemConfig ingredient in recipe.Ingredients)
                {
                    needed[ingredient.Id] = needed.GetValueOrDefault(ingredient.Id) + 1;
                }

                if (needed.Count == contents.Count &&
                    needed.All(pair => contents.GetValueOrDefault(pair.Key) == pair.Value))
                {
                    return recipe;
                }
            }

            return null;
        }

        private void Discover(CraftRecipeConfig recipe)
        {
            if (_discoveredIds.Add(recipe.Id))
            {
                RecipeDiscovered?.Invoke(recipe);
            }
        }

        private void ReturnContentsToInventory()
        {
            foreach (ItemStack stack in Grid.Stacks)
            {
                for (int i = 0; i < stack.Count; i++)
                {
                    if (!_inventory.TryAddItem(stack.Config.Id))
                    {
                        _eventBus.RaiseEvent(new ItemDropRequestedEvent(stack.Config, 1));
                    }
                }
            }

            Grid.Clear();
            Changed?.Invoke();
        }
    }
}
