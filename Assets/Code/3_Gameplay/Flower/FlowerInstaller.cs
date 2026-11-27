using Code.Infrastructure.DebugServices;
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

#if UNITY_EDITOR 
            Container.Bind<FlowerSpawnerDebugAction>()
                     .FromNewComponentOnNewGameObject()
                     .WithGameObjectName($"{nameof(FlowerSpawnerDebugAction)}")
                     // лямбда дергается уже в runtime-фазе, когда контейнер точно достроен.
                     .UnderTransform(_ => Container.Resolve<DebugContainer>().transform)
                     .AsSingle()
                     .NonLazy();
#endif
        }
    }
}
