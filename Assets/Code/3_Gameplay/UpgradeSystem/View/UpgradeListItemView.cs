using TMPro;
using UnityEngine;

namespace Code.Gameplay.UpgradeSystem.View
{
    public sealed class UpgradeListItemView : MonoBehaviour
    {
        [SerializeField] private TMP_Text _title;
        [SerializeField] private TMP_Text _level;

        public void Setup(UpgradeInfo info)
        {
            _title.text = info.Title;
            _level.text = $"{info.Level}/{info.MaxLevel}";
        }
    }
}
