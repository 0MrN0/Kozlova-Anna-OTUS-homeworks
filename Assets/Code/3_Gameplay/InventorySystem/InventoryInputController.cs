using System;
using Code.Infrastructure.Inputs;

namespace Code.Gameplay.InventorySystem
{
    public sealed class InventoryInputController : IDisposable
    {
        private readonly IInputService _inputService;
        private readonly InventoryWindowPresenter _presenter;

        public InventoryInputController(
            IInputService inputService,
            InventoryWindowPresenter presenter)
        {
            _inputService = inputService;
            _presenter = presenter;

            _inputService.InventoryKeyPressed += OnInventoryKey;
        }

        public void Dispose()
        {
            _inputService.InventoryKeyPressed -= OnInventoryKey;
        }

        private void OnInventoryKey()
        {
            if (_presenter.IsOpen)
            {
                _presenter.Hide();
            }
            else
            {
                _presenter.Show();
            }
        }
    }
}
