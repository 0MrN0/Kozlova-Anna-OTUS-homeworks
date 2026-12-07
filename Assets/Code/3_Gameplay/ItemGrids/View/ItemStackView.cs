using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Code.Gameplay.ItemGrids.View
{
    public sealed class ItemStackView : MonoBehaviour, IPointerDownHandler
    {
        private const float DoubleClickMaxDelay = 0.3f;

        private static readonly Color NormalColor = Color.white;
        private static readonly Color GreyedColor = new(0.6f, 0.6f, 0.6f, 0.6f);

        [SerializeField] private ItemStackCountView _countView;

        public int StackId { get; private set; }
        public event Action<int, Vector2> Pressed;
        public event Action<int> DoubleClicked;

        private readonly List<Image> _cells = new();
        private bool _interactable = true;
        private Vector2 _cellSize;
        private float _lastPressTime = -1f;

        public void Init(ItemStackViewData data, Vector2 cellSize, bool interactable = true)
        {
            StackId = data.Id;
            _interactable = interactable;
            _cellSize = cellSize;

            var rect = (RectTransform)transform;
            rect.anchorMin = rect.anchorMax = new Vector2(0f, 1f);
            rect.pivot = new Vector2(0f, 1f);
            rect.anchoredPosition = new Vector2(
                data.AnchorCell.x * cellSize.x,
                -data.AnchorCell.y * cellSize.y);

            RebuildCells(data.Cells, data.RotationQuarterTurns);
            SetGreyed(false);

            _countView.Rect.SetAsLastSibling();
            _countView.SetCount(data.Count);
        }

        public void SetColor(Color color)
        {
            foreach (Image cell in _cells)
            {
                cell.color = color;
            }
        }

        public void SetGreyed(bool greyed)
        {
            SetColor(greyed ? GreyedColor : NormalColor);
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (!_interactable || eventData.button != PointerEventData.InputButton.Left)
            {
                return;
            }

            float time = Time.unscaledTime;
            if (time - _lastPressTime <= DoubleClickMaxDelay)
            {
                _lastPressTime = -1f;
                DoubleClicked?.Invoke(StackId);
                return;
            }

            _lastPressTime = time;
            Pressed?.Invoke(StackId, eventData.position);
        }

        private void RebuildCells(ItemCellViewData[] cells, int rotationQuarterTurns)
        {
            RectTransform labelRect = _countView.Rect;
            labelRect.SetParent(transform, false);

            foreach (Image cell in _cells)
            {
                Destroy(cell.gameObject);
            }

            _cells.Clear();
            Quaternion spriteRotation = Quaternion.Euler(0f, 0f, -90f * rotationQuarterTurns);

            int maxX = 0;
            int maxY = 0;
            Vector2Int labelCell = cells[0].Delta;
            RectTransform labelParent = null;
            foreach (ItemCellViewData cellData in cells)
            {
                var go = new GameObject("Cell", typeof(RectTransform), typeof(Image));
                var rect = (RectTransform)go.transform;
                rect.SetParent(transform, false);
                rect.anchorMin = rect.anchorMax = new Vector2(0f, 1f);
                rect.pivot = new Vector2(0.5f, 0.5f);
                rect.sizeDelta = _cellSize;
                rect.localRotation = spriteRotation;
                rect.anchoredPosition = new Vector2(
                    (cellData.Delta.x + 0.5f) * _cellSize.x,
                    -(cellData.Delta.y + 0.5f) * _cellSize.y);

                var image = go.GetComponent<Image>();
                image.sprite = cellData.Sprite;
                image.raycastTarget = _interactable;
                _cells.Add(image);

                if (cellData.Delta.x > maxX) maxX = cellData.Delta.x;
                if (cellData.Delta.y > maxY) maxY = cellData.Delta.y;
                if (labelParent == null ||
                    cellData.Delta.y > labelCell.y ||
                    (cellData.Delta.y == labelCell.y && cellData.Delta.x > labelCell.x))
                {
                    labelCell = cellData.Delta;
                    labelParent = rect;
                }
            }
            labelRect.SetParent(labelParent, false);
            labelRect.pivot = new Vector2(1f, 0f);

            var corners = new Vector3[4];
            labelParent.GetWorldCorners(corners);
            float cornerMaxX = corners[0].x;
            float cornerMinY = corners[0].y;
            foreach (Vector3 corner in corners)
            {
                if (corner.x > cornerMaxX) cornerMaxX = corner.x;
                if (corner.y < cornerMinY) cornerMinY = corner.y;
            }

            labelRect.position = new Vector3(cornerMaxX, cornerMinY, corners[0].z);
            labelRect.rotation = Quaternion.identity;

            ((RectTransform)transform).sizeDelta = new Vector2(
                (maxX + 1) * _cellSize.x,
                (maxY + 1) * _cellSize.y);
        }
    }
}
