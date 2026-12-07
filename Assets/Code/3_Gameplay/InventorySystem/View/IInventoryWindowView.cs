using System;
using System.Collections.Generic;
using Code.Gameplay.ItemGrids.View;
using UnityEngine;

namespace Code.Gameplay.InventorySystem.View
{
    public interface IInventoryWindowView
    {
        event Action<int, Vector2> StackPressed;
        event Action<Vector2> DragTick;
        event Action<Vector2> DragReleased;
        event Action RotatePressed;

        void Show(int width, int height, Vector2 cellSize, IReadOnlyList<ItemStackViewData> stacks);
        void Hide();
        void RefreshStacks(IReadOnlyList<ItemStackViewData> stacks);

        void SetStackGreyed(int stackId, bool greyed);
        void SetGhost(ItemStackViewData data, Vector2 screenPos);
        void SetGhostData(ItemStackViewData data);
        void SetGhostPosition(Vector2 screenPos);
        void SetGhostState(GhostVisualState state);
        void ClearGhost();

        bool TryScreenToCell(Vector2 screenPos, out Vector2Int cell);
    }
}
