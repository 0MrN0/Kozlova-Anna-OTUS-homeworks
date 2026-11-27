using UnityEngine;
using Zenject;

namespace Code.Gameplay.Flower
{
    public sealed class FlowerSpawnerDebugAction : MonoBehaviour
    {
        private FlowerSpawner _spawner;

        [Inject]
        public void Construct(FlowerSpawner spawner)
        {
            _spawner = spawner;
        }

        [ContextMenu("RespawnFlowers")]
        public void Respawn()
        {
            if (!Application.isPlaying)
            {
                Debug.LogWarning($"{nameof(FlowerSpawnerDebugAction)} works only in PlayMode.");
                return;
            }
            _spawner.Respawn();
        }
    }
}
