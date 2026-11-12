using System;
using Code.Gameplay.ScoreSystem.Events;
using Code.Infrastructure.EventBus;

namespace Code.Gameplay.ScoreSystem
{
    public sealed class ScoreController : IDisposable
    {
        private readonly IEventBus _eventBus;
        private readonly ScoreStorage _storage;
        private readonly ScoreView _view;

        public ScoreController(ScoreStorage storage, ScoreView view, IEventBus eventBus)
        {
            _storage = storage;
            _view = view;
            _eventBus = eventBus;

            _view.SetupScore(_storage.Score);
            _eventBus.Subscribe<ScoreChangedEvent>(OnScoreChanged);
        }

        private void OnScoreChanged(ScoreChangedEvent evt)
        {
            _view.SetupScoreWithAnimation(evt.Score);
        }

        public void Dispose()
        {
            _eventBus.Unsubscribe<ScoreChangedEvent>(OnScoreChanged);
        }
    }
}