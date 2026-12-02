using System.Collections.Generic;
using UnityEngine;

namespace Code.Gameplay.InventorySystem.View
{

    public sealed class InventoryWindowView : MonoBehaviour, IInventoryWindowView
    {

        public void Show(IReadOnlyList<ItemStackViewData> stackViewData)
        {
            gameObject.SetActive(true);
        }

        public void Hide()
        {
            gameObject.SetActive(false);
        }
    }

    public struct ItemStackViewData
    {
        // public Sprite Icon;
        // public int Count;
        // public Vector3 Position;
    }
}