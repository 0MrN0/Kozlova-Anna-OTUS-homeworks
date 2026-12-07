using Code.Gameplay.ItemGrids.Model;
using UnityEngine;

namespace Code.Gameplay.InventorySystem.Model
{
    [CreateAssetMenu(menuName = "Configs / Inventory", fileName = "InventoryConfig")]
    public sealed class InventoryConfig : ScriptableObject
    {
        [field: SerializeField] public int GridWidth { get; private set; } = 5;
        [field: SerializeField] public int GridHeight { get; private set; } = 3;
        [field: SerializeField] public Vector2 CellSize { get; private set; } = new(64f, 64f);

        [Header("Debug: стартовый предмет для теста")]
        [field: SerializeField] public ItemConfig TestItem { get; private set; }
        [field: SerializeField] public int TestItemCount { get; private set; } = 1;
    }
}
