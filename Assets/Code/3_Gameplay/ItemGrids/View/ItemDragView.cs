using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Code.Gameplay.ItemGrids.View
{
    public sealed class ItemDragView : MonoBehaviour, IItemDragView
    {
        private static readonly Color ValidColor = new(0.2f, 0.9f, 0.2f, 0.7f);
        private static readonly Color InvalidColor = new(0.9f, 0.2f, 0.2f, 0.7f);
        private static readonly Color OutsideColor = new(1f, 1f, 1f, 0.25f);

        [SerializeField] private ItemStackView _stackPrefab;

        public event Action<Vector2> DragTick;
        public event Action<Vector2> DragReleased;
        public event Action RotatePressed;

        private ItemStackView _ghost;
        private Vector2 _cellSize;
        private bool _tracking;

        public void BeginTracking()
        {
            _tracking = true;
        }

        public void EndTracking()
        {
            _tracking = false;
        }

        public void SetGhost(ItemStackViewData data, Vector2 cellSize, Vector2 screenPos)
        {
            ClearGhost();
            _cellSize = cellSize;
            _ghost = Instantiate(_stackPrefab, (RectTransform)transform);
            _ghost.Init(data, _cellSize, interactable: false);
            _ghost.transform.SetAsLastSibling();
            SetGhostPosition(screenPos);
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

        public void ClearGhost()
        {
            if (_ghost != null)
            {
                Destroy(_ghost.gameObject);
                _ghost = null;
            }
        }

        private void Update()
        {
            if (!_tracking || Mouse.current == null)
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
    }
}
