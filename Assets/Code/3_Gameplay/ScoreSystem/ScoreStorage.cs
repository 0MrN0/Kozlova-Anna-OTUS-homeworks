using System;
using Code.Core.Contracts;
using Code.Core.Data;
using Code.Gameplay.ScoreSystem.Events;
using Code.Infrastructure.EventBus;
using Code.Infrastructure.SaveLoad;

namespace Code.Gameplay.ScoreSystem
{
    public sealed class ScoreStorage : ISaveLoad
    {
        public long Score { get; private set; }

        private readonly IEventBus _eventBus;
        private readonly ISaveLoadAggregate _saveLoadAggregate;

        public ScoreStorage(ISaveLoadAggregate saveLoadAggregate, IEventBus eventBus)
        {
            _eventBus = eventBus;
            _saveLoadAggregate = saveLoadAggregate;
            _saveLoadAggregate.Register(this);
        }

        public void AddScore(long score)
        {
            Score += score;
            _eventBus.RaiseEvent(new ScoreChangedEvent(Score));
        }

        public void Save(PlayerProgress progress)
        {
            progress.Score = Score;
        }

        public void Load(PlayerProgress progress)
        {
            Score = progress.Score;
            _eventBus.RaiseEvent(new ScoreChangedEvent(Score));
        }
    }
}