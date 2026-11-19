using System.Collections.Generic;
using Code.Core.Data;

namespace Code.Gameplay.UpgradeSystem
{
    public interface IUpgradeService
    {
        IReadOnlyList<UpgradeCardConfig> GetOffers(int count);
        IReadOnlyList<UpgradeInfo> GetUpgrades();
        void Apply(UpgradeId id);
        int GetLevel(UpgradeId id);
    }
}