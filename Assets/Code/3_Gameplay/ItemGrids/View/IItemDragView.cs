using System;
using UnityEngine;

namespace Code.Gameplay.ItemGrids.View
{
    public interface IItemDragView
    {
        event Action<Vector2> DragTick;
        event Action<Vector2> DragReleased;
        event Action RotatePressed;

        void BeginTracking();
        void EndTracking();

        void SetGhost(ItemStackViewData data, Vector2 cellSize, Vector2 screenPos);
        void SetGhostData(ItemStackViewData data);
        void SetGhostPosition(Vector2 screenPos);
        void SetGhostState(GhostVisualState state);
        void ClearGhost();
    }
}
