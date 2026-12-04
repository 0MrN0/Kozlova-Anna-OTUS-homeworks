using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Code.Gameplay.InventorySystem.Model
{
    public sealed class InventoryGrid
    {
        public int Width { get; private set; }
        public int Height { get; private set; }
        public IReadOnlyList<ItemStack> Stacks => _stacks;

        private ItemStack[,] _cells;
        private readonly List<ItemStack> _stacks = new();

        public InventoryGrid(int width, int height)
        {
            Width = width;
            Height = height;
            _cells = new ItemStack[width, height];
        }

        public void Resize(int width, int height)
        {
            if (width < Width || height < Height)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(width), "Resize поддерживает только расширение сетки.");
            }

            var resized = new ItemStack[width, height];
            for (int x = 0; x < Width; x++)
            {
                for (int y = 0; y < Height; y++)
                {
                    resized[x, y] = _cells[x, y];
                }
            }

            _cells = resized;
            Width = width;
            Height = height;
        }

        public ItemStack StackAt(Vector2Int cell)
        {
            return IsInside(cell) ? _cells[cell.x, cell.y] : null;
        }

        public bool CanPlace(
            IReadOnlyList<Vector2Int> shape,
            Vector2Int anchor,
            ItemStack ignore = null)
        {
            foreach (Vector2Int delta in shape)
            {
                Vector2Int cell = anchor + delta;
                if (!IsInside(cell))
                {
                    return false;
                }

                ItemStack occupant = _cells[cell.x, cell.y];
                if (occupant != null && occupant != ignore)
                {
                    return false;
                }
            }

            return true;
        }

        public bool TryPlace(ItemStack stack, Vector2Int anchor)
        {
            if (!CanPlace(stack.Deltas, anchor))
            {
                return false;
            }

            List<Vector2Int> normalized =
                ShapeRotation.Normalize(stack.Deltas, anchor, out Vector2Int normalizedAnchor);

            stack.SetPlacedState(normalizedAnchor, normalized);
            foreach (Vector2Int delta in normalized)
            {
                Vector2Int cell = normalizedAnchor + delta;
                _cells[cell.x, cell.y] = stack;
            }

            _stacks.Add(stack);
            return true;
        }

        public void RemoveStack(ItemStack stack)
        {
            foreach (Vector2Int delta in stack.Deltas)
            {
                Vector2Int cell = stack.AnchorPosition + delta;
                if (IsInside(cell) && _cells[cell.x, cell.y] == stack)
                {
                    _cells[cell.x, cell.y] = null;
                }
            }

            _stacks.Remove(stack);
        }

        public ItemStack FindMergeTarget(
            IReadOnlyList<Vector2Int> shape,
            Vector2Int anchor,
            ItemId id,
            ItemStack ignore = null)
        {
            var visited = new HashSet<ItemStack>();
            foreach (Vector2Int delta in shape)
            {
                ItemStack occupant = StackAt(anchor + delta);
                if (occupant == null || occupant == ignore || occupant.Config.Id != id)
                {
                    continue;
                }

                if (visited.Add(occupant) && occupant.Count < occupant.Config.MaxStack)
                {
                    return occupant;
                }
            }

            return null;
        }

        public ItemStack FindIncompleteStack(ItemId id)
        {
            return _stacks.FirstOrDefault(s =>
                s.Config.Id == id && s.Count < s.Config.MaxStack);
        }

        public bool TryFindPlace(
            ItemConfig config,
            out Vector2Int anchor,
            out List<Vector2Int> shape,
            out int rotationIndex)
        {
            var shapes = new List<List<Vector2Int>> { ExtractShape(config) };
            for (int i = 0; i < 3; i++)
            {
                List<Vector2Int> rotated = ShapeRotation.Rotate(shapes[shapes.Count - 1]);
                shapes.Add(ShapeRotation.Normalize(rotated, Vector2Int.zero, out _));
            }

            for (int rotation = 0; rotation < shapes.Count; rotation++)
            {
                List<Vector2Int> candidate = shapes[rotation];
                for (int y = 0; y < Height; y++)
                {
                    for (int x = 0; x < Width; x++)
                    {
                        var cell = new Vector2Int(x, y);
                        if (CanPlace(candidate, cell))
                        {
                            anchor = cell;
                            shape = candidate;
                            rotationIndex = rotation;
                            return true;
                        }
                    }
                }
            }

            anchor = default;
            shape = null;
            rotationIndex = 0;
            return false;
        }

        public bool TryAddItem(ItemConfig config, out ItemStack result)
        {
            ItemStack incomplete = FindIncompleteStack(config.Id);
            if (incomplete != null)
            {
                incomplete.AddAmount(1);
                result = incomplete;
                return true;
            }

            if (!TryFindPlace(config, out Vector2Int anchor, out List<Vector2Int> shape,
                              out int rotationIndex))
            {
                result = null;
                return false;
            }

            var stack = new ItemStack(config, 1);
            stack.SetShape(shape, rotationIndex);
            TryPlace(stack, anchor);
            result = stack;
            return true;
        }

        private static List<Vector2Int> ExtractShape(ItemConfig config)
        {
            var shape = new List<Vector2Int>(config.Cells.Length);
            foreach (ItemConfig.SpriteCell cell in config.Cells)
            {
                shape.Add(cell.Delta);
            }

            return shape;
        }

        private bool IsInside(Vector2Int cell)
        {
            return cell.x >= 0 && cell.x < Width && cell.y >= 0 && cell.y < Height;
        }
    }
}
