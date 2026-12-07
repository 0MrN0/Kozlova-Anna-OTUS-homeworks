using UnityEngine;

namespace Code.Gameplay.CraftingSystem
{
    [CreateAssetMenu(menuName = "Configs / Crafting", fileName = "CraftingConfig")]
    public sealed class CraftingConfig : ScriptableObject
    {
        [field: SerializeField] public int GridWidth { get; private set; } = 3;
        [field: SerializeField] public int GridHeight { get; private set; } = 3;
        [field: SerializeField] public Vector2 CellSize { get; private set; } = new(64f, 64f);
    }
}
