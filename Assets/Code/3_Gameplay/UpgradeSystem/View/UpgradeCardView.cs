using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Code.Gameplay.UpgradeSystem.View
{
    public sealed class UpgradeCardView : MonoBehaviour
    {
        [SerializeField] private TMP_Text _title;
        [SerializeField] private TMP_Text _description;
        [SerializeField] private Button _button;

        private Action _onClick;

        public void Setup(UpgradeCardConfig config, Action onClick)
        {
            _title.text = config.Title;
            _description.text = config.Description;

            _button.onClick.RemoveListener(HandleClick);
            _onClick = onClick;
            _button.onClick.AddListener(HandleClick);
        }

        private void HandleClick() => _onClick?.Invoke();

        private void OnDestroy()
        {
            _button.onClick.RemoveListener(HandleClick);
            _onClick = null;
        }
    }
}
