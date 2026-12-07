using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Code.Gameplay.ItemGrids.View
{
    public sealed class ItemStackCountView : MonoBehaviour
    {
        [SerializeField] private TMP_Text _label;
        [SerializeField] private Graphic _background;

        public RectTransform Rect => (RectTransform)transform;

        private void Awake()
        {
            if (_label == null)
            {
                Debug.LogError($"{nameof(ItemStackCountView)} on '{name}': _label is not assigned.", this);
                enabled = false;
                return;
            }

            _label.raycastTarget = false;
            if (_background != null)
            {
                _background.raycastTarget = false;
            }
        }

        public void SetCount(int count)
        {
            if (_label == null) return;

            _label.text = count.ToString();
        }
    }
}
