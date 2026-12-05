using System.Collections.Generic;
using UnityEngine;

namespace Code.Gameplay.UpgradeSystem.Effects
{
    internal static class UpgradeMath
    {
        public static float TotalMultiplier(IReadOnlyList<UpgradeContribution> contributions)
        {
            float mult = 1f;
            foreach (UpgradeContribution contribution in contributions)
                mult *= Mathf.Pow(contribution.Config.AmountPerLevel, contribution.Level);
            return mult;
        }

        public static float TotalBonus(IReadOnlyList<UpgradeContribution> contributions)
        {
            float bonus = 0f;
            foreach (UpgradeContribution contribution in contributions)
                bonus += contribution.Config.AmountPerLevel * contribution.Level;
            return bonus;
        }
    }
}
