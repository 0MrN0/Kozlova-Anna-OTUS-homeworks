using Code.Core.Data;
using UnityEngine;

namespace Code.Gameplay.UpgradeSystem
{
    public enum UpgradeEffectType
    {
        MoveSpeed,
        ScoreGain,
        AddInventoryRow,
        AddInventoryColumn,
    }
    
    [CreateAssetMenu(menuName = "Configs / Upgrade Card", fileName = "UpgradeCardConfig")]
    public sealed class UpgradeCardConfig : ScriptableObject
    {
        [field: SerializeField] public UpgradeId Id { get; private set; }
        [field: SerializeField] public string Title { get; private set; }
        [field: SerializeField] public string Description { get; private set; }
        [field: SerializeField] public UpgradeEffectType EffectType { get; private set; }
        [field: SerializeField] public int MaxLevel { get; private set; } = 3;
        [field: SerializeField] public float AmountPerLevel { get; private set; } = 1f;
    }
}