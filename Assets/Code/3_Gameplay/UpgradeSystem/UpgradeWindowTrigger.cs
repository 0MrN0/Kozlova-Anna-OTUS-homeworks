using System;
using Code.Gameplay.ScoreSystem.Events;
using Code.Infrastructure.EventBus;

namespace Code.Gameplay.UpgradeSystem
{
    public sealed class UpgradeWindowTrigger : IDisposable
    {
        private readonly IEventBus _eventBus;
        private readonly UpgradeWindowPresenter _presenter;
        private readonly BattleBalanceConfig _balanceConfig;

        private long _lastThreshold;
        private int _pending;

        public UpgradeWindowTrigger(IEventBus eventBus, UpgradeWindowPresenter presenter, BattleBalanceConfig balanceConfig)
        {
            _eventBus = eventBus;
            _presenter = presenter;
            _balanceConfig = balanceConfig;
            _eventBus.Subscribe<ScoreChangedEvent>(OnScoreChanged);
            _eventBus.Subscribe<ScoreRestoredEvent>(OnScoreRestored);
            _presenter.Closed += OnWindowClosed;
        }

        private void OnScoreChanged(ScoreChangedEvent evt)
        {
            long threshold = _balanceConfig.UpgradeScoreThreshold;
            long passed = evt.Score / threshold * threshold;

            if (passed > _lastThreshold)
            {
                _pending += (int)((passed - _lastThreshold) / threshold);
                _lastThreshold = passed;
                TryOpenNext();
            }
        }

        private void OnScoreRestored(ScoreRestoredEvent evt)
        {
            _lastThreshold = evt.Score / _balanceConfig.UpgradeScoreThreshold * _balanceConfig.UpgradeScoreThreshold;
        }

        private void OnWindowClosed()
        {
            TryOpenNext();
        }

        private void TryOpenNext()
        {
            while (_pending > 0 && !_presenter.IsOpen)
            {
                if (!_presenter.Open())
                {
                    _pending = 0;
                    break;
                }

                _pending--;
            }
        }

        public void Dispose()
        {
            _eventBus.Unsubscribe<ScoreChangedEvent>(OnScoreChanged);
            _eventBus.Unsubscribe<ScoreRestoredEvent>(OnScoreRestored);
            _presenter.Closed -= OnWindowClosed;
        }
    }
}
