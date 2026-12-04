using System;
using System.Collections.Generic;
using UnityEngine;

namespace Code.Gameplay.InventorySystem.Model
{
    public sealed class ItemStack
    {
        public ItemConfig Config { get; }
        public int Count { get; private set; }
        public Vector2Int AnchorPosition { get; private set; }
        public int RotationIndex { get; private set; }
        public IReadOnlyList<StackCell> Cells => _cells;

        public IReadOnlyList<Vector2Int> Deltas
        {
            get
            {
                if (_deltasCache == null)
                {
                    _deltasCache = new List<Vector2Int>(_cells.Count);
                    foreach (StackCell cell in _cells)
                    {
                        _deltasCache.Add(cell.Delta);
                    }
                }

                return _deltasCache;
            }
        }

        private readonly List<StackCell> _cells;
        private List<Vector2Int> _deltasCache;

        public ItemStack(ItemConfig config, int count)
        {
            Config = config != null ? config : throw new ArgumentNullException(nameof(config));
            Count = Math.Clamp(count, 1, config.MaxStack);
            _cells = new List<StackCell>(config.Cells.Length);
            foreach (ItemConfig.SpriteCell cell in config.Cells)
            {
                _cells.Add(new StackCell(cell.Delta, cell.Sprite));
            }
        }

        public static ItemStack CreateGhost(ItemStack source)
        {
            var ghost = new ItemStack(source.Config, source.Count);
            ghost._cells.Clear();
            ghost._cells.AddRange(source._cells);
            ghost.RotationIndex = source.RotationIndex;
            return ghost;
        }

        public void Rotate()
        {
            for (int i = 0; i < _cells.Count; i++)
            {
                _cells[i] = new StackCell(
                    ShapeRotation.RotateDelta(_cells[i].Delta),
                    _cells[i].Sprite);
            }

            RotationIndex = (RotationIndex + 1) % 4;
            _deltasCache = null;
        }

        public int AddAmount(int amount)
        {
            int space = Config.MaxStack - Count;
            int added = Math.Min(space, amount);
            Count += added;
            return amount - added;
        }

        internal void SetCount(int count) => Count = count;

        internal void SetShape(IReadOnlyList<Vector2Int> deltas, int rotationIndex)
        {
            for (int i = 0; i < _cells.Count; i++)
            {
                _cells[i] = new StackCell(deltas[i], _cells[i].Sprite);
            }

            RotationIndex = rotationIndex;
            _deltasCache = null;
        }

        internal void SetPlacedState(Vector2Int anchor, IReadOnlyList<Vector2Int> deltas)
        {
            AnchorPosition = anchor;
            SetShape(deltas, RotationIndex);
        }
    }
}
