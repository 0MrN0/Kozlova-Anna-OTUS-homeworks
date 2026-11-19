using System.Collections.Generic;

namespace Code.Gameplay.UpgradeSystem.View
{
    public interface IUpgradeListView
    {
        void Show(IReadOnlyList<UpgradeInfo> upgrades);
    }
}
