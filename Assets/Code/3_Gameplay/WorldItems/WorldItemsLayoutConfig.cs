using System;
using Code.Gameplay.InventorySystem.Model;
using UnityEngine;

namespace Code.Gameplay.WorldItems
{
    [CreateAssetMenu(menuName = "Configs / World Items Layout", fileName = "WorldItemsLayoutConfig")]
    public sealed class WorldItemsLayoutConfig : ScriptableObject
    {
        [Serializable]
        public sealed class Entry
        {
            public ItemConfig Item;
            public Vector2 Position;
        }

        [field: SerializeField] public Entry[] Items { get; private set; } = Array.Empty<Entry>();
    }
}
