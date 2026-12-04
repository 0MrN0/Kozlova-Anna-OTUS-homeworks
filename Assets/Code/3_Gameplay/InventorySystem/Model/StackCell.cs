using UnityEngine;

namespace Code.Gameplay.InventorySystem.Model
{
    public readonly struct StackCell
    {
        public readonly Vector2Int Delta;
        public readonly Sprite Sprite;

        public StackCell(Vector2Int delta, Sprite sprite)
        {
            Delta = delta;
            Sprite = sprite;
        }
    }
}
