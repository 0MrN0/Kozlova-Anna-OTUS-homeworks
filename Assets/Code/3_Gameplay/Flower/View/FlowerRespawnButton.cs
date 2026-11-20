using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace Code.Gameplay.Flower.View
{
    public sealed class FlowerRespawnButton : MonoBehaviour
    {
        [SerializeField] private Button _button;

        private FlowerSpawner _spawner;

        [Inject]
        public void Construct(FlowerSpawner spawner)
        {
            _spawner = spawner;
        }

        private void Start()
        {
            _button.onClick.AddListener(_spawner.Respawn);
        }

        private void OnDestroy()
        {
            _button.onClick.RemoveListener(_spawner.Respawn);
        }
    }
}
