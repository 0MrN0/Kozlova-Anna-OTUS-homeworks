using System;
using System.Collections.Generic;
using Code.Core.Data;

namespace Code.Gameplay.UpgradeSystem.View
{
    public interface IUpgradeWindowView
    {
        event Action<UpgradeId> CardChosen;
        void Show(IReadOnlyList<UpgradeCardConfig> offers);
        void Hide();
    }
}
