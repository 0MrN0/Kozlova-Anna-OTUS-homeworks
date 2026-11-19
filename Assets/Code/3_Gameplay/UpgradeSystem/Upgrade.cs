using System;
using Code.Core.Data;

namespace Code.Gameplay.UpgradeSystem
{
    public sealed class Upgrade
    {
        public UpgradeId Id { get; }
        public int Level { get; private set; }
        public int MaxLevel { get; }

        public bool CanTakeMore => Level < MaxLevel;

        public Upgrade(UpgradeId id, int maxLevel)
        {
            if (maxLevel < 1)
                throw new ArgumentOutOfRangeException(nameof(maxLevel));

            Id = id;
            MaxLevel = maxLevel;
        }

        public void Take()
        {
            if (!CanTakeMore)
                throw new InvalidOperationException($"Апгрейд {Id} достиг максимума ({MaxLevel})");

            Level++;
        }

        public void Restore(int level)
        {
            if (level < 0 || level > MaxLevel)
                throw new ArgumentOutOfRangeException(nameof(level));

            Level = level;
        }
    }
}
