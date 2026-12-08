using UnityEngine;

namespace Code.Gameplay.CraftingSystem.View
{
    public struct CraftRecipeViewData
    {
        public Sprite[] Ingredients;
        public Sprite Result;

        public static CraftRecipeViewData FromConfig(CraftRecipeConfig recipe)
        {
            var ingredients = new Sprite[recipe.Ingredients.Length];
            for (int i = 0; i < recipe.Ingredients.Length; i++)
            {
                ingredients[i] = recipe.Ingredients[i].WorldSprite;
            }

            return new CraftRecipeViewData
            {
                Ingredients = ingredients,
                Result = recipe.Result.WorldSprite,
            };
        }
    }
}
