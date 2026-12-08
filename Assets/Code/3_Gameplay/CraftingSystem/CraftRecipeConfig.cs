using Code.Gameplay.ItemGrids.Model;
using UnityEngine;

namespace Code.Gameplay.CraftingSystem
{
    [CreateAssetMenu(menuName = "Configs / Craft Recipe", fileName = "CraftRecipe")]
    public sealed class CraftRecipeConfig : ScriptableObject
    {
        [field: SerializeField] public CraftRecipeId Id { get; private set; }
        [field: SerializeField] public ItemConfig[] Ingredients { get; private set; }
        [field: SerializeField] public ItemConfig Result { get; private set; }
    }
}
