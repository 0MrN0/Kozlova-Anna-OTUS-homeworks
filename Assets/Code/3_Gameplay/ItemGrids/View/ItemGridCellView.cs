using UnityEngine;

namespace Code.Gameplay.ItemGrids.View
{
    public sealed class ItemGridCellView : MonoBehaviour
    {
        public void SetPlacement(Vector2Int cell, Vector2 size)
        {
            var rect = (RectTransform)transform;
            rect.anchorMin = rect.anchorMax = new Vector2(0f, 1f);
            rect.pivot = new Vector2(0f, 1f);
            rect.sizeDelta = size;
            rect.anchoredPosition = new Vector2(cell.x * size.x, -cell.y * size.y);
        }
    }
}
