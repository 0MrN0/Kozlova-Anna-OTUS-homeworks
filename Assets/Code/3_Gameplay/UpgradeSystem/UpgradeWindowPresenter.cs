using System;
using System.Collections.Generic;
using Code.Core.Data;
using Code.Gameplay.UpgradeSystem.View;

namespace Code.Gameplay.UpgradeSystem
{
    public sealed class UpgradeWindowPresenter : IDisposable
    {
        private const int OffersCount = 3;

        private readonly IUpgradeService _service;
        private readonly IUpgradeWindowView _view;

        private bool _isOpen;

        public event Action Closed;

        public bool IsOpen => _isOpen;

        public UpgradeWindowPresenter(IUpgradeService service, IUpgradeWindowView view)
        {
            _service = service;
            _view = view;
            _view.CardChosen += OnCardChosen;
        }

        public bool Open()
        {
            if (_isOpen)
                return false;

            IReadOnlyList<UpgradeCardConfig> offers = _service.GetOffers(OffersCount);
            if (offers.Count == 0)
                return false;

            _isOpen = true;
            _view.Show(offers);
            return true;
        }

        private void OnCardChosen(UpgradeId id)
        {
            _service.Apply(id);
            _view.Hide();
            _isOpen = false;
            Closed?.Invoke();
        }

        public void Dispose()
        {
            _view.CardChosen -= OnCardChosen;
        }
    }
}
