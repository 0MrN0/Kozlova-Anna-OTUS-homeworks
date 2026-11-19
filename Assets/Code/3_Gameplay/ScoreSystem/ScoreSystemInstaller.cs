using Zenject;

namespace Code.Gameplay.ScoreSystem
{
    public sealed class ScoreSystemInstaller : Installer<ScoreSystemInstaller>
    {
        public override void InstallBindings()
        {
            Container.Bind<ScoreView>().FromComponentInHierarchy().AsSingle();
            Container.BindInterfacesAndSelfTo<ScoreStorage>().AsSingle();
            Container.BindInterfacesAndSelfTo<ScoreController>().AsSingle().NonLazy();
        }
    }
}