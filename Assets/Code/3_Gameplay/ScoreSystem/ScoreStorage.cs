using System;
using Code.Core.Contracts;
using Code.Core.Data;
using Code.Gameplay.ScoreSystem.Events;
using Code.Infrastructure.EventBus;
using Code.Infrastructure.SaveLoad;

namespace Code.Gameplay.ScoreSystem
{
    public sealed class ScoreStorage : ISaveLoad, IScoreMultiplier
    {
        public long Score { get; private set; }

        private readonly IEventBus _eventBus;
        private readonly ISaveLoadAggregate _saveLoadAggregate;
        private float _scoreMult = 1f;

        public ScoreStorage(ISaveLoadAggregate saveLoadAggregate, IEventBus eventBus)
        {
            _eventBus = eventBus;
            _saveLoadAggregate = saveLoadAggregate;
            _saveLoadAggregate.Register(this);
        }

        public void AddScore(long score)
        {
            Score += (long)Math.Round(score * _scoreMult, MidpointRounding.AwayFromZero);
            _eventBus.RaiseEvent(new ScoreChangedEvent(Score));
        }

        public void Save(PlayerProgress progress)
        {
            progress.Score = Score;
        }

        public void Load(PlayerProgress progress)
        {
            Score = progress.Score;
            _eventBus.RaiseEvent(new ScoreRestoredEvent(Score));
        }

        public void SetScoreMultiplier(float mult)
        {
            _scoreMult = mult;
        }
    }
}