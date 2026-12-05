using System;
using System.Collections.Generic;
using UnityEngine;

namespace Code.Gameplay.InventorySystem.Model
{
    [CreateAssetMenu(menuName = "Configs / Inventory Item", fileName = "ItemConfig")]
    public sealed class ItemConfig : ScriptableObject
    {
        [Serializable]
        public sealed class SpriteCell
        {
            public Vector2Int Delta;
            public Sprite Sprite;
        }

        [field: SerializeField] public ItemId Id { get; private set; }
        [field: SerializeField] public string Title { get; private set; }
        [field: SerializeField] public int MaxStack { get; private set; } = 1;

        [field: SerializeField]
        public SpriteCell[] Cells { get; private set; } = { new SpriteCell { Delta = Vector2Int.zero } };

        [field: SerializeField] public Sprite WorldSprite { get; private set; }

        public List<Vector2Int> GetShapeDeltas()
        {
            var shape = new List<Vector2Int>(Cells.Length);
            foreach (SpriteCell cell in Cells)
            {
                shape.Add(cell.Delta);
            }

            return shape;
        }
    }
}
