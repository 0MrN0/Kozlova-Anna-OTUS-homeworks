using System.Collections.Generic;
using UnityEngine;

namespace Code.Gameplay.UpgradeSystem.View
{
    public sealed class UpgradeListView : MonoBehaviour, IUpgradeListView
    {
        [SerializeField] private UpgradeListItemView _itemPrefab;
        [SerializeField] private Transform _itemsRoot;

        public void Show(IReadOnlyList<UpgradeInfo> upgrades)
        {
            foreach (Transform child in _itemsRoot)
                Destroy(child.gameObject);

            foreach (UpgradeInfo info in upgrades)
                Instantiate(_itemPrefab, _itemsRoot).Setup(info);
        }
    }
}
