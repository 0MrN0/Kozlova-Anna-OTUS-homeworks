using UnityEngine;

namespace Code.Gameplay
{
    [CreateAssetMenu(menuName = "Configs / Battle Balance", fileName = "BattleBalanceConfig")]
    public sealed class BattleBalanceConfig : ScriptableObject
    {
        [field: SerializeField] public int FlowersPerSpawn { get; private set; } = 30;
        [field: SerializeField] public long UpgradeScoreThreshold { get; private set; } = 25;
    }
}
