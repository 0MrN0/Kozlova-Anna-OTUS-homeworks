namespace Code.Gameplay.ScoreSystem.Events
{
    public readonly struct ScoreRestoredEvent
    {
        public readonly long Score;
        public ScoreRestoredEvent(long score)
        {
            Score = score;
        }
    }
}
