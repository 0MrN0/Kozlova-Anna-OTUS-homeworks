using System.Collections.Generic;
using Code.Core.UI.Events;
using Code.Gameplay.InventorySystem.View;
using Code.Infrastructure.EventBus;

namespace Code.Gameplay.InventorySystem
{
    public sealed class InventoryWindowPresenter
    {
        public bool IsOpen { get; private set; }

        private readonly IInventoryWindowView _view;
        private readonly IEventBus _eventBus;

        public InventoryWindowPresenter(IInventoryWindowView view, IEventBus eventBus)
        {
            _view = view;
            _eventBus = eventBus;
        }

        public void Show()
        {
            if (IsOpen) return;
            IsOpen = true;
            _view.Show(new List<ItemStackViewData>());
            _eventBus.RaiseEvent(new WindowOpenedEvent());
        }

        public void Hide()
        {
            if (!IsOpen) return;
            IsOpen = false;
            _view.Hide();
            _eventBus.RaiseEvent(new WindowClosedEvent());
        }
    }
}