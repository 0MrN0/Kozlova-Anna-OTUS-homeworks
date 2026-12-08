using System;
using System.Collections.Generic;
using Code.Gameplay.ItemGrids.View;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace Code.Gameplay.CraftingSystem.View
{
    public sealed class CraftingView : MonoBehaviour, ICraftingView
    {
        private static readonly Color FlashColor = new(0.9f, 0.2f, 0.2f);

        [SerializeField] private ItemGridView _gridView;
        [SerializeField] private Button _craftButton;
        [SerializeField] private Image _craftButtonImage;
        [SerializeField] private RectTransform _recipesRoot;
        [SerializeField] private CraftRecipeEntryView _recipeEntryPrefab;

        public event Action CraftPressed;

        public ItemGridView GridView => _gridView;

        private void Awake()
        {
            _craftButton.onClick.AddListener(OnCraftClicked);
        }

        private void OnDestroy()
        {
            _craftButton.onClick.RemoveListener(OnCraftClicked);
        }

        public void SetCraftInteractable(bool interactable)
        {
            _craftButton.interactable = interactable;
        }

        public void FlashCraftButton()
        {
            _craftButtonImage.DOKill();
            _craftButtonImage.color = Color.white;
            _craftButtonImage.DOColor(FlashColor, 0.2f)
                             .SetLoops(2, LoopType.Yoyo)
                             .SetLink(gameObject);
        }

        public void SetRecipes(IReadOnlyList<CraftRecipeViewData> recipes)
        {
            foreach (Transform child in _recipesRoot)
            {
                Destroy(child.gameObject);
            }

            foreach (CraftRecipeViewData data in recipes)
            {
                Instantiate(_recipeEntryPrefab, _recipesRoot).Init(data);
            }
        }

        private void OnCraftClicked()
        {
            CraftPressed?.Invoke();
        }
    }
}
