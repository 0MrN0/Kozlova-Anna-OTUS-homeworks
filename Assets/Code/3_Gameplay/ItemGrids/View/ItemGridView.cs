using System;
using System.Collections.Generic;
using UnityEngine;

namespace Code.Gameplay.ItemGrids.View
{
    public sealed class ItemGridView : MonoBehaviour
    {
        [SerializeField] private RectTransform _gridRoot;
        [SerializeField] private RectTransform _stacksRoot;
        [SerializeField] private ItemGridCellView _cellPrefab;
        [SerializeField] private ItemStackView _stackPrefab;

        public event Action<int, Vector2> StackPressed;
        public event Action<int> StackDoubleClicked;

        public Vector2 CellSize { get; private set; }

        private int _width;
        private int _height;
        private readonly Dictionary<int, ItemStackView> _stackViews = new();

        private void Awake()
        {
            _gridRoot.pivot = new Vector2(0f, 1f);
        }

        public void Setup(int width, int height, Vector2 cellSize)
        {
            _width = width;
            _height = height;
            CellSize = cellSize;
            BuildGrid();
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
                view.Init(data, CellSize);
                view.Pressed += OnStackPressed;
                view.DoubleClicked += OnStackDoubleClicked;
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

        public bool TryScreenToCell(Vector2 screenPos, out Vector2Int cell)
        {
            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                _gridRoot, screenPos, null, out Vector2 local);

            int x = Mathf.FloorToInt(local.x / CellSize.x);
            int y = Mathf.FloorToInt(-local.y / CellSize.y);
            if (x < 0 || y < 0 || x >= _width || y >= _height)
            {
                cell = default;
                return false;
            }

            cell = new Vector2Int(x, y);
            return true;
        }

        private void BuildGrid()
        {
            foreach (Transform child in _gridRoot)
            {
                Destroy(child.gameObject);
            }

            _gridRoot.sizeDelta = new Vector2(_width * CellSize.x, _height * CellSize.y);
            for (int y = 0; y < _height; y++)
            {
                for (int x = 0; x < _width; x++)
                {
                    ItemGridCellView cell = Instantiate(_cellPrefab, _gridRoot);
                    cell.SetPlacement(new Vector2Int(x, y), CellSize);
                }
            }
        }

        private void OnStackPressed(int stackId, Vector2 screenPos)
        {
            StackPressed?.Invoke(stackId, screenPos);
        }

        private void OnStackDoubleClicked(int stackId)
        {
            StackDoubleClicked?.Invoke(stackId);
        }
    }
}
