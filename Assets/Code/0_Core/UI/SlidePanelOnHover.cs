using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Code.Core.UI
{
    public sealed class SlidePanelOnHover : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        [SerializeField] private RectTransform _panel;
        [SerializeField] private Vector2 _hiddenOffset = new(-320f, 0f);
        [SerializeField] private float _duration = 0.3f;
        [SerializeField] private Ease _ease = Ease.OutCubic;

        private Vector2 _shownPosition;
        private Tweener _tweener;

        private void Awake()
        {
            if (_panel == null)
                _panel = (RectTransform)transform;

            _shownPosition = _panel.anchoredPosition;
            _panel.anchoredPosition = _shownPosition + _hiddenOffset;
        }

        public void OnPointerEnter(PointerEventData eventData) => SlideTo(_shownPosition);

        public void OnPointerExit(PointerEventData eventData) => SlideTo(_shownPosition + _hiddenOffset);

        private void SlideTo(Vector2 target)
        {
            _tweener?.Kill();
            _tweener = _panel.DOAnchorPos(target, _duration).SetEase(_ease);
        }

        private void OnDisable()
        {
            _tweener?.Kill();
            _tweener = null;
        }
    }
}
