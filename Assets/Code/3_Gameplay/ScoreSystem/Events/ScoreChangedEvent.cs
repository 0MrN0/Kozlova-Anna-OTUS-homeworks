namespace Code.Gameplay.ScoreSystem.Events
{
    public readonly struct ScoreChangedEvent
    {
        public readonly long Score;
        public ScoreChangedEvent(long score)
        {
            Score = score;
        }
    }
}