namespace Code.Gameplay.UpgradeSystem.Effects
{
    public readonly struct UpgradeContribution
    {
        public readonly UpgradeCardConfig Config;
        public readonly int Level;

        public UpgradeContribution(UpgradeCardConfig config, int level)
        {
            Config = config;
            Level = level;
        }
    }
}
