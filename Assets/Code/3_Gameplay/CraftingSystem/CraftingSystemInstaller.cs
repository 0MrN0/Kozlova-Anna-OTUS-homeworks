using Code.Gameplay.CraftingSystem.View;
using System.Collections.Generic;
using Zenject;

namespace Code.Gameplay.CraftingSystem
{
    public sealed class CraftingSystemInstaller : Installer<CraftingConfig, CraftRecipeConfig[], CraftingSystemInstaller>
    {
        private readonly CraftingConfig _config;
        private readonly CraftRecipeConfig[] _recipes;

        public CraftingSystemInstaller(CraftingConfig config, CraftRecipeConfig[] recipes)
        {
            _config = config;
            _recipes = recipes;
        }

        public override void InstallBindings()
        {
            Container.Bind<CraftingConfig>().FromInstance(_config).AsSingle();
            Container.Bind<IReadOnlyList<CraftRecipeConfig>>()
                     .To<CraftRecipeConfig[]>()
                     .FromInstance(_recipes)
                     .AsSingle();
            Container.Bind<CraftingService>().AsSingle().NonLazy();

            Container.Bind<ICraftingView>()
                     .To<CraftingView>()
                     .FromComponentInHierarchy(includeInactive: true)
                     .AsSingle();
            Container.Bind<CraftingPresenter>().AsSingle().NonLazy();
        }
    }
}
