namespace Code.Gameplay.UpgradeSystem
{
    public readonly struct UpgradeInfo
    {
        public readonly string Title;
        public readonly int Level;
        public readonly int MaxLevel;

        public UpgradeInfo(string title, int level, int maxLevel)
        {
            Title = title;
            Level = level;
            MaxLevel = maxLevel;
        }
    }
}
