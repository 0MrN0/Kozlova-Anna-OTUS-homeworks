using UnityEngine;
using Zenject;

namespace Code.Gameplay.InventorySystem
{
    public sealed class InventoryResizeDebugAction : MonoBehaviour
    {
        [SerializeField] private int _width = 6;
        [SerializeField] private int _height = 3;

        private InventoryWindowPresenter _presenter;

        [Inject]
        public void Construct(InventoryWindowPresenter presenter)
        {
            _presenter = presenter;
        }

        [ContextMenu("Resize Inventory")]
        public void Resize()
        {
            if (!Application.isPlaying)
            {
                Debug.LogWarning($"{nameof(InventoryResizeDebugAction)} works only in PlayMode.");
                return;
            }

            _presenter.ResizeGrid(_width, _height);
        }
    }
}
