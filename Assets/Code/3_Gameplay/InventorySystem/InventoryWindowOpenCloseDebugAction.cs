using UnityEngine;
using Zenject;

namespace Code.Gameplay.InventorySystem
{
    public sealed class InventoryWindowOpenCloseDebugAction : MonoBehaviour
    {
        private InventoryWindowPresenter _presenter;

        [Inject]
        public void Construct(InventoryWindowPresenter presenter)
        {
            _presenter = presenter;
        }

        [ContextMenu("Open-Close InventoryWindow")]
        public void ToggleWindow()
        {
            if (!Application.isPlaying)
            {
                Debug.LogWarning($"{nameof(InventoryWindowOpenCloseDebugAction)} works only in PlayMode.");
                return;
            }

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