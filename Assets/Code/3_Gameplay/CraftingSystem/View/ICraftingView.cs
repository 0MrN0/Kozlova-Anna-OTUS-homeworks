using System;
using System.Collections.Generic;
using Code.Gameplay.ItemGrids.View;

namespace Code.Gameplay.CraftingSystem.View
{
    public interface ICraftingView
    {
        ItemGridView GridView { get; }

        event Action CraftPressed;

        void SetCraftInteractable(bool interactable);
        void FlashCraftButton();
        void SetRecipes(IReadOnlyList<CraftRecipeViewData> recipes);
    }
}
