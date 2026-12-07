using System;
using System.Collections.Generic;
using Code.Gameplay.ItemGrids.View;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Code.Gameplay.InventorySystem.View
{
    public sealed class InventoryWindowView : MonoBehaviour, IInventoryWindowView
    {
        private static readonly Color ValidColor = new(0.2f, 0.9f, 0.2f, 0.7f);
        private static readonly Color InvalidColor = new(0.9f, 0.2f, 0.2f, 0.7f);
        private static readonly Color OutsideColor = new(1f, 1f, 1f, 0.25f);

        [SerializeField] private RectTransform _gridRoot;
        [SerializeField] private RectTransform _stacksRoot;
        [SerializeField] private ItemGridCellView _cellPrefab;
        [SerializeField] private ItemStackView _stackPrefab;

        private void Awake()
        {
            _gridRoot.pivot = new Vector2(0f, 1f);
        }

        public event Action<int, Vector2> StackPressed;
        public event Action<Vector2> DragTick;
        public event Action<Vector2> DragReleased;
        public event Action RotatePressed;

        private Vector2 _cellSize;
        private int _width;
        private int _height;
        private readonly Dictionary<int, ItemStackView> _stackViews = new();
        private ItemStackView _ghost;
        private bool _dragActive;

        public void Show(
            int width,
            int height,
            Vector2 cellSize,
            IReadOnlyList<ItemStackViewData> stacks)
        {
            _width = width;
            _height = height;
            _cellSize = cellSize;
            BuildGrid();
            RefreshStacks(stacks);
            gameObject.SetActive(true);
        }

        public void Hide()
        {
            CancelGhost();
            gameObject.SetActive(false);
        }

        public void RefreshStacks(IReadOnlyList<ItemStackViewData> stacks)
        {
            foreach (ItemStackView view in _stackViews.Values)
            {
                Destroy(view.gameObject);
            }

            _stackViews.Clear();
            foreach (ItemStackViewData data in stacks)
            {
                var view = Instantiate(_stackPrefab, _stacksRoot);
                view.Init(data, _cellSize);
                view.Pressed += OnStackPressed;
                _stackViews[data.Id] = view;
            }
        }

        public void SetStackGreyed(int stackId, bool greyed)
        {
            if (_stackViews.TryGetValue(stackId, out ItemStackView view))
            {
                view.SetGreyed(greyed);
            }
        }

        public void SetGhost(ItemStackViewData data, Vector2 screenPos)
        {
            _ghost = Instantiate(_stackPrefab, (RectTransform)transform);
            _ghost.Init(data, _cellSize, interactable: false);
            _ghost.transform.SetAsLastSibling();
            SetGhostPosition(screenPos);
            _dragActive = true;
        }

        public void SetGhostData(ItemStackViewData data)
        {
            if (_ghost != null)
            {
                _ghost.Init(data, _cellSize, interactable: false);
            }
        }

        public void SetGhostPosition(Vector2 screenPos)
        {
            if (_ghost == null)
            {
                return;
            }

            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                (RectTransform)transform, screenPos, null, out Vector2 local);

            ((RectTransform)_ghost.transform).localPosition =
                local + new Vector2(-_cellSize.x * 0.5f, _cellSize.y * 0.5f);
        }

        public void SetGhostState(GhostVisualState state)
        {
            if (_ghost == null)
            {
                return;
            }

            _ghost.SetColor(state switch
            {
                GhostVisualState.Valid => ValidColor,
                GhostVisualState.Invalid => InvalidColor,
                _ => OutsideColor,
            });
        }

        public void ClearGhost() => CancelGhost();

        public bool TryScreenToCell(Vector2 screenPos, out Vector2Int cell)
        {
            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                _gridRoot, screenPos, null, out Vector2 local);

            int x = Mathf.FloorToInt(local.x / _cellSize.x);
            int y = Mathf.FloorToInt(-local.y / _cellSize.y);
            if (x < 0 || y < 0 || x >= _width || y >= _height)
            {
                cell = default;
                return false;
            }

            cell = new Vector2Int(x, y);
            return true;
        }

        private void Update()
        {
            if (!_dragActive || Mouse.current == null)
            {
                return;
            }

            Vector2 position = Mouse.current.position.ReadValue();
            DragTick?.Invoke(position);
            if (Mouse.current.leftButton.wasReleasedThisFrame)
            {
                DragReleased?.Invoke(position);
            }
            else if (Mouse.current.rightButton.wasPressedThisFrame)
            {
                RotatePressed?.Invoke();
            }
        }

        private void BuildGrid()
        {
            foreach (Transform child in _gridRoot)
            {
                Destroy(child.gameObject);
            }

            _gridRoot.sizeDelta = new Vector2(_width * _cellSize.x, _height * _cellSize.y);
            for (int y = 0; y < _height; y++)
            {
                for (int x = 0; x < _width; x++)
                {
                    ItemGridCellView cell = Instantiate(_cellPrefab, _gridRoot);
                    cell.SetPlacement(new Vector2Int(x, y), _cellSize);
                }
            }
        }

        private void OnStackPressed(int stackId, Vector2 screenPos)
        {
            StackPressed?.Invoke(stackId, screenPos);
        }

        private void CancelGhost()
        {
            _dragActive = false;
            if (_ghost != null)
            {
                Destroy(_ghost.gameObject);
                _ghost = null;
            }
        }
    }
}
