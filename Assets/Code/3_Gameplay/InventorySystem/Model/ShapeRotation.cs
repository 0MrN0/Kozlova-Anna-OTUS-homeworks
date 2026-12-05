using System.Collections.Generic;
using UnityEngine;

namespace Code.Gameplay.InventorySystem.Model
{
    public static class ShapeRotation
    {
        public static Vector2Int RotateDelta(Vector2Int delta) => new(-delta.y, delta.x);

        public static List<Vector2Int> Rotate(IReadOnlyList<Vector2Int> deltas)
        {
            var result = new List<Vector2Int>(deltas.Count);
            foreach (Vector2Int delta in deltas)
            {
                result.Add(RotateDelta(delta));
            }

            return result;
        }

        public static List<Vector2Int> RotateNormalized(IReadOnlyList<Vector2Int> deltas, int quarterTurns)
        {
            List<Vector2Int> result = new(deltas);
            for (int i = 0; i < quarterTurns; i++)
            {
                result = Rotate(result);
            }

            return Normalize(result, Vector2Int.zero, out _);
        }

        public static List<Vector2Int> Normalize(
            IReadOnlyList<Vector2Int> deltas,
            Vector2Int anchor,
            out Vector2Int normalizedAnchor)
        {
            int minX = int.MaxValue;
            int minY = int.MaxValue;
            foreach (Vector2Int delta in deltas)
            {
                if (delta.x < minX) minX = delta.x;
                if (delta.y < minY) minY = delta.y;
            }

            normalizedAnchor = anchor + new Vector2Int(minX, minY);

            var result = new List<Vector2Int>(deltas.Count);
            foreach (Vector2Int delta in deltas)
            {
                result.Add(new Vector2Int(delta.x - minX, delta.y - minY));
            }

            return result;
        }
    }
}
