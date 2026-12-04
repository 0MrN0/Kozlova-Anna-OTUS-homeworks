using UnityEngine;
using Code.Infrastructure.DI;
using Code.Infrastructure.SceneLoad;
using Zenject;
using Code.GameModes;
using Code.Infrastructure.Inputs;
using Code.Infrastructure.SaveLoad;
using Code.Infrastructure.EventBus;
using Code.Gameplay.ScoreSystem.Events;
using Code.Gameplay.UpgradeSystem.Events;
using Code.Gameplay.InventorySystem.Events;
using Code.Core.UI.Events;

namespace Code.Infrastructure.Installers
{
    public sealed class ProjectInstaller : MonoInstaller
    {
        [SerializeField] private LoadingCurtain _curtainPrefab;

        public override void InstallBindings()
        {
            DiInstaller.Install(Container);
            EventBusInstaller.Install(Container);
            UiEventsInstaller.Install(Container);
            ScoreEventsInstaller.Install(Container);
            UpgradeEventsInstaller.Install(Container);
            InventoryEventsInstaller.Install(Container);
            SceneLoadingInstaller.Install(Container, _curtainPrefab);
            InputInstaller.Install(Container);
            GameModeInstaller.Install(Container);
            SaveLoadInstaller.Install(Container);
        }
    }
}