using System;
using System.Collections.Generic;
using Code.Gameplay.InventorySystem.Model;
using UnityEngine;

namespace Code.Gameplay.InventorySystem
{
    public sealed class InventoryService
    {
        public event Action Changed;

        public InventoryGrid Grid { get; }

        private readonly Dictionary<ItemId, ItemConfig> _configs = new();

        public InventoryService(InventoryConfig config, IReadOnlyList<ItemConfig> items)
        {
            Grid = new InventoryGrid(config.GridWidth, config.GridHeight);
            foreach (ItemConfig item in items)
            {
                _configs[item.Id] = item;
            }

            if (config.TestItem != null)
            {
                for (int i = 0; i < config.TestItemCount; i++)
                {
                    Grid.TryAddItem(config.TestItem, out _);
                }
            }
        }

        public bool TryAddItem(ItemId id)
        {
            if (!_configs.TryGetValue(id, out ItemConfig config))
            {
                Debug.LogError($"No {nameof(ItemConfig)} for {id}");
                return false;
            }

            if (!Grid.TryAddItem(config, out _))
            {
                return false;
            }

            Changed?.Invoke();
            return true;
        }
    }
}
