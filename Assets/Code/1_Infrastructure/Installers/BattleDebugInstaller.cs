using Code.Gameplay.Flower;
using Code.Gameplay.InventorySystem;
using Code.Infrastructure.DebugServices;
using Code.Infrastructure.Inputs;
using UnityEngine;
using Zenject;

namespace Code.Infrastructure.Installers
{
    public sealed class BattleDebugInstaller: MonoInstaller
    {
        [SerializeField] private DebugContainer _debugObjectsContainer;

        public override void InstallBindings()
        {
#if UNITY_EDITOR 
            Container.Bind<FlowerSpawnerDebugAction>()
                     .FromNewComponentOnNewGameObject()
                     .WithGameObjectName($"{nameof(FlowerSpawnerDebugAction)}")
                     .UnderTransform(_debugObjectsContainer.transform)
                     .AsSingle()
                     .NonLazy();
            Container.Bind<DisablePlayerInputDebugAction>()
                     .FromNewComponentOnNewGameObject()
                     .WithGameObjectName($"{nameof(DisablePlayerInputDebugAction)}")
                     .UnderTransform(_debugObjectsContainer.transform)
                     .AsSingle()
                     .NonLazy();
            Container.Bind<InventoryWindowOpenCloseDebugAction>()
                     .FromNewComponentOnNewGameObject()
                     .WithGameObjectName($"{nameof(InventoryWindowOpenCloseDebugAction)}")
                     .UnderTransform(_debugObjectsContainer.transform)
                     .AsSingle()
                     .NonLazy();
#endif
        }
    }
}