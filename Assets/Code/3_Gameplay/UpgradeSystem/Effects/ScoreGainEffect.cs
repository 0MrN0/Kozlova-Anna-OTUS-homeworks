using System.Collections.Generic;
using Code.Gameplay.ScoreSystem;

namespace Code.Gameplay.UpgradeSystem.Effects
{
    public sealed class ScoreGainEffect : IUpgradeEffect
    {
        public UpgradeEffectType Type => UpgradeEffectType.ScoreGain;
        private readonly IScoreMultiplier _scoreMultiplier;

        public ScoreGainEffect(IScoreMultiplier scoreMultiplier)
        {
            _scoreMultiplier = scoreMultiplier;
        }

        public void Recalculate(IReadOnlyList<UpgradeContribution> contributions)
        {
            _scoreMultiplier.SetScoreMultiplier(UpgradeMath.TotalMultiplier(contributions));
        }
    }
}
