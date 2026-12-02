using System;
using System.Collections.Generic;
using Code.Core.Data;
using Code.Core.UI.Events;
using Code.Gameplay.UpgradeSystem.View;
using Code.Infrastructure.EventBus;

namespace Code.Gameplay.UpgradeSystem
{
    public sealed class UpgradeWindowPresenter : IDisposable
    {
        private const int OffersCount = 3;

        private readonly IUpgradeService _service;
        private readonly IUpgradeWindowView _view;
        private readonly IEventBus _eventBus;

        private bool _isOpen;

        public event Action Closed;

        public bool IsOpen => _isOpen;

        public UpgradeWindowPresenter(IUpgradeService service, IUpgradeWindowView view, IEventBus eventBus)
        {
            _service = service;
            _view = view;
            _view.CardChosen += OnCardChosen;
            _eventBus = eventBus;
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
            _eventBus.RaiseEvent(new WindowOpenedEvent());
            return true;
        }

        private void OnCardChosen(UpgradeId id)
        {
            _service.Apply(id);
            _view.Hide();
            _eventBus.RaiseEvent(new WindowClosedEvent());
            _isOpen = false;
            Closed?.Invoke();
        }

        public void Dispose()
        {
            _view.CardChosen -= OnCardChosen;
        }
    }
}
