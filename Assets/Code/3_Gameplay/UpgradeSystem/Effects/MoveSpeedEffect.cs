using System.Collections.Generic;
using Code.Gameplay.Player;

namespace Code.Gameplay.UpgradeSystem.Effects
{
    public sealed class MoveSpeedEffect : IUpgradeEffect
    {
        public UpgradeEffectType Type => UpgradeEffectType.MoveSpeed;
        private readonly ISpeedMultiplier _speedMultiplier;

        public MoveSpeedEffect(ISpeedMultiplier speedMultiplier)
        {
            _speedMultiplier = speedMultiplier;
        }

        public void Recalculate(IReadOnlyList<UpgradeContribution> contributions)
        {
            _speedMultiplier.SetSpeedMultiplier(UpgradeMath.TotalMultiplier(contributions));
        }
    }
}
