using UnityEngine;
using Zenject;

namespace Code.Gameplay.ScoreSystem
{
    public sealed class AddScoreDebugAction : MonoBehaviour
    {
        [SerializeField] private long _scoreForAdd = 40L;

        private ScoreStorage _scoreStorage;

        [Inject]
        public void Construct(ScoreStorage scoreStorage)
        {
            _scoreStorage = scoreStorage;
        }

        [ContextMenu("AddScore")]
        public void AddScore()
        {
            if (!Application.isPlaying)
            {
                Debug.LogWarning($"{nameof(AddScoreDebugAction)} works only in PlayMode.");
                return;
            }

            _scoreStorage.AddScore(_scoreForAdd);
        }
    }
}