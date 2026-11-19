using System.Collections.Generic;

namespace Code.Gameplay.UpgradeSystem.Effects
{
    public interface IUpgradeEffect
    {
        UpgradeEffectType Type { get; }
        void Recalculate(IReadOnlyList<UpgradeContribution> contributions);
    }
}
