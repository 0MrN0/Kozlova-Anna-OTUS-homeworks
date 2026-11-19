using System;
using Code.Gameplay.UpgradeSystem.Events;
using Code.Gameplay.UpgradeSystem.View;
using Code.Infrastructure.EventBus;

namespace Code.Gameplay.UpgradeSystem
{
    public sealed class UpgradeListPresenter : IDisposable
    {
        private readonly IUpgradeService _service;
        private readonly IUpgradeListView _view;
        private readonly IEventBus _eventBus;

        public UpgradeListPresenter(IUpgradeService service, IUpgradeListView view, IEventBus eventBus)
        {
            _service = service;
            _view = view;
            _eventBus = eventBus;

            _eventBus.Subscribe<UpgradeChangedEvent>(OnUpgradeChanged);
            Refresh();
        }

        private void OnUpgradeChanged(UpgradeChangedEvent evt) => Refresh();

        private void Refresh() => _view.Show(_service.GetUpgrades());

        public void Dispose()
        {
            _eventBus.Unsubscribe<UpgradeChangedEvent>(OnUpgradeChanged);
        }
    }
}
