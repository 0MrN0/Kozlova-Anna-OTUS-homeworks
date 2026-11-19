using System;
using System.Collections.Generic;
using Code.Core.Data;
using UnityEngine;

namespace Code.Gameplay.UpgradeSystem.View
{
    public sealed class UpgradeWindowView : MonoBehaviour, IUpgradeWindowView
    {
        [SerializeField] private UpgradeCardView[] _cards;

        public event Action<UpgradeId> CardChosen;

        public void Show(IReadOnlyList<UpgradeCardConfig> offers)
        {
            for (int i = 0; i < _cards.Length; i++)
            {
                if (i < offers.Count)
                {
                    UpgradeCardConfig config = offers[i];
                    _cards[i].gameObject.SetActive(true);
                    _cards[i].Setup(config, () => CardChosen?.Invoke(config.Id));
                }
                else
                {
                    _cards[i].gameObject.SetActive(false);
                }
            }

            gameObject.SetActive(true);
        }

        public void Hide() => gameObject.SetActive(false);
    }
}
