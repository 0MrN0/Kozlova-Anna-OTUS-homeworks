using Zenject;

namespace Code.Gameplay.ScoreSystem.Events
{
    public sealed class ScoreEventsInstaller : Installer<ScoreEventsInstaller>
    {
        public override void InstallBindings()
        {
            Container.DeclareSignal<ScoreChangedEvent>();
            Container.DeclareSignal<ScoreRestoredEvent>();
        }
    }
}