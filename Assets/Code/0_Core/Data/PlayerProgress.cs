using System;
using System.Collections.Generic;
using Code.Gameplay.CraftingSystem;
using Code.Gameplay.ItemGrids.Model;
using UnityEngine;

namespace Code.Core.Data
{
    [Serializable]
    public sealed class PlayerProgress
    {
        public Vector2 PlayerPosition;
        public long Score;
        public List<UpgradeProgress> Upgrades = new();
        public List<WorldItemProgress> WorldItems = new();
        public List<InventoryStackProgress> InventoryStacks = new();
        public int InventoryWidth;
        public int InventoryHeight;
        public List<CraftRecipeId> DiscoveredRecipes = new();
    }

    [Serializable]
    public sealed class UpgradeProgress
    {
        public UpgradeId Id;
        public int Level;
    }

    [Serializable]
    public sealed class WorldItemProgress
    {
        public ItemId Item;
        public Vector2 Position;
    }

    [Serializable]
    public sealed class InventoryStackProgress
    {
        public ItemId Item;
        public int Count;
        public Vector2Int Anchor;
        public int RotationIndex;
    }
}
