using System;
using System.Collections.Generic;
using Code.Core.Contracts;
using Code.Core.Data;
using Code.Gameplay.InventorySystem.Model;
using Code.Gameplay.ItemGrids.Model;
using Code.Infrastructure.SaveLoad;
using UnityEngine;

namespace Code.Gameplay.InventorySystem
{
    public sealed class InventoryService : ISaveLoad, IDisposable
    {
        public event Action Changed;

        public ItemGrid Grid { get; }

        private readonly Dictionary<ItemId, ItemConfig> _configs = new();
        private readonly ISaveLoadAggregate _saveLoadAggregate;

        public InventoryService(
            InventoryConfig config,
            IReadOnlyList<ItemConfig> items,
            ISaveLoadAggregate saveLoadAggregate)
        {
            Grid = new ItemGrid(config.GridWidth, config.GridHeight);
            _saveLoadAggregate = saveLoadAggregate;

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

            _saveLoadAggregate.Register(this);
        }

        public void Dispose()
        {
            _saveLoadAggregate.Unregister(this);
        }

        public void Resize(int width, int height)
        {
            if (width == Grid.Width && height == Grid.Height)
            {
                return;
            }

            Grid.Resize(width, height);
            Changed?.Invoke();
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

        public void RemoveOne(ItemStack stack)
        {
            if (stack.Count <= 1)
            {
                Grid.RemoveStack(stack);
            }
            else
            {
                stack.SetCount(stack.Count - 1);
            }

            Changed?.Invoke();
        }

        public void Save(PlayerProgress progress)
        {
            progress.InventoryWidth = Grid.Width;
            progress.InventoryHeight = Grid.Height;
            progress.InventoryStacks.Clear();
            foreach (ItemStack stack in Grid.Stacks)
            {
                progress.InventoryStacks.Add(new InventoryStackProgress
                {
                    Item = stack.Config.Id,
                    Count = stack.Count,
                    Anchor = stack.AnchorPosition,
                    RotationIndex = stack.RotationIndex,
                });
            }
        }

        public void Load(PlayerProgress progress)
        {
            if (progress.InventoryWidth > Grid.Width || progress.InventoryHeight > Grid.Height)
            {
                Grid.Resize(
                    Math.Max(progress.InventoryWidth, Grid.Width),
                    Math.Max(progress.InventoryHeight, Grid.Height));
            }

            Grid.Clear();
            foreach (InventoryStackProgress record in progress.InventoryStacks)
            {
                if (!_configs.TryGetValue(record.Item, out ItemConfig config))
                {
                    Debug.LogError($"No {nameof(ItemConfig)} for {record.Item}");
                    continue;
                }

                var stack = new ItemStack(config, record.Count);
                stack.SetShape(
                    ShapeRotation.RotateNormalized(config.GetShapeDeltas(), record.RotationIndex),
                    record.RotationIndex);

                if (!Grid.TryPlace(stack, record.Anchor))
                {
                    Debug.LogError($"Failed to restore {record.Item} at {record.Anchor}");
                }
            }

            Changed?.Invoke();
        }
    }
}
