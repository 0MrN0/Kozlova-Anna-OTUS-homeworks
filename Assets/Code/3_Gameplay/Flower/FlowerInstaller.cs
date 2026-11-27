using Zenject;

namespace Code.Gameplay.Flower
{
    public sealed class FlowerInstaller : Installer<FlowerConfig[], FlowerInstaller>
    {
        private readonly FlowerConfig[] _configs;

        public FlowerInstaller(FlowerConfig[] configs)
        {
            _configs = configs;
        }

        public override void InstallBindings()
        {
            Container.BindInterfacesAndSelfTo<FlowerFactory>().AsSingle();
            Container.BindInterfacesAndSelfTo<FlowerSpawner>()
                      .AsSingle()
                      .WithArguments(_configs)
                      .NonLazy();
        }
    }
}
