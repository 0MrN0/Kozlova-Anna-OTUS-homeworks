using Code.Gameplay.InventorySystem;
using Code.Gameplay.ScoreSystem;
using Code.Infrastructure.DebugServices;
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
            Container.Bind<InventoryWindowOpenCloseDebugAction>()
                     .FromNewComponentOnNewGameObject()
                     .WithGameObjectName($"{nameof(InventoryWindowOpenCloseDebugAction)}")
                     .UnderTransform(_debugObjectsContainer.transform)
                     .AsSingle()
                     .NonLazy();
            Container.Bind<InventoryResizeDebugAction>()
                     .FromNewComponentOnNewGameObject()
                     .WithGameObjectName($"{nameof(InventoryResizeDebugAction)}")
                     .UnderTransform(_debugObjectsContainer.transform)
                     .AsSingle()
                     .NonLazy();
            Container.Bind<AddScoreDebugAction>()
                     .FromNewComponentOnNewGameObject()
                     .WithGameObjectName($"{nameof(AddScoreDebugAction)}")
                     .UnderTransform(_debugObjectsContainer.transform)
                     .AsSingle()
                     .NonLazy();
#endif
        }
    }
}