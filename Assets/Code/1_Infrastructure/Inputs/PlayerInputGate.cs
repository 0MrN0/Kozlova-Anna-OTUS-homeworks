using Code.Core.UI.Events;
using Code.Infrastructure.EventBus;

namespace Code.Infrastructure.Inputs
{
    public sealed class PlayerInputGate
    {
        private readonly IEventBus _eventBus;
        private readonly IInputService _inputService;

        private int _windowCounter = 0;

        public PlayerInputGate(IEventBus eventBus, IInputService inputService)
        {
            _eventBus = eventBus;
            _inputService = inputService;

            _eventBus.Subscribe<WindowOpenedEvent>(OnWindowOpened);
            _eventBus.Subscribe<WindowClosedEvent>(OnWindowClosed);
        }

        public void ResetWindowCounter()
        {
            _windowCounter = 0;
        }

        private void OnWindowClosed(WindowClosedEvent evt)
        {
            _windowCounter--;
            if (_windowCounter == 0)
            {
                _inputService.EnablePlayerInputMap();
            }
        }

        private void OnWindowOpened(WindowOpenedEvent evt)
        {
            _windowCounter++;
            if (_inputService.IsPlayerInputMapEnabled())
            {
                _inputService.DisablePlayerInputMap();
            }
        }
    }
}