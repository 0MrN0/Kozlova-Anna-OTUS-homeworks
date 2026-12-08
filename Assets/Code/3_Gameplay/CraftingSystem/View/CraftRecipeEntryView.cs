using UnityEngine;
using UnityEngine.UI;

namespace Code.Gameplay.CraftingSystem.View
{
    public sealed class CraftRecipeEntryView : MonoBehaviour
    {
        [SerializeField] private RectTransform _ingredientsRoot;
        [SerializeField] private Image _iconPrefab;
        [SerializeField] private Image _resultIcon;

        public void Init(CraftRecipeViewData data)
        {
            foreach (Transform child in _ingredientsRoot)
            {
                Destroy(child.gameObject);
            }

            foreach (Sprite icon in data.Ingredients)
            {
                Image image = Instantiate(_iconPrefab, _ingredientsRoot);
                image.sprite = icon;
                image.preserveAspect = true;
            }

            _resultIcon.sprite = data.Result;
            _resultIcon.preserveAspect = true;
        }
    }
}
