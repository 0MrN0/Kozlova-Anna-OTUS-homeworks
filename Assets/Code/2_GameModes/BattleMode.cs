using Code.Core.Data;
using Code.Infrastructure.SceneLoad;
using Code.Infrastructure.DI.ModeDI;
using Cysharp.Threading.Tasks;
using Code.Infrastructure.Inputs;
using System;
using Code.Infrastructure.SaveLoad;

namespace Code.GameModes
{
    public sealed class BattleMode : IGameMode, IExitToMenuRequester
    {
        public event Action BattleExitRequested;

        private readonly ISceneLoader _sceneLoader;
        private readonly IInputService _input;
        private readonly IModeDiService _modeDi;
        private readonly ILoadingCurtain _curtain;
        private readonly ISaveLoadAggregate _saveLoadAggregate;
        private readonly PlayerInputGate _playerInputGate;

        public BattleMode(ISceneLoader sceneLoader, IModeDiService localDI, ILoadingCurtain curtain, IInputService input, ISaveLoadAggregate saveLoadAggregate, PlayerInputGate inputGate)
        {
            _sceneLoader = sceneLoader;
            _input = input;
            _modeDi = localDI;
            _curtain = curtain;
            _saveLoadAggregate = saveLoadAggregate;
            _playerInputGate = inputGate;
        }

        public void Enter()
        {
            EnterAsync().Forget();
        }

        private async UniTaskVoid EnterAsync()
        {
            if (_saveLoadAggregate.IsNeedLoadGame)
                _saveLoadAggregate.ReadProgress();
            else
                _saveLoadAggregate.ResetProgress();

            await _sceneLoader.Load((int)GameScene.Battle);
            _modeDi.WarmUp();
            _curtain.Hide().Forget();
            _input.EnablePlayerInputMap();
            _playerInputGate.ResetWindowCounter();
        }

        public void Exit()
        {
            _saveLoadAggregate.Cleanup();
            _modeDi.CleanUp();
            _curtain.Show();
        }

        public void Tick()
        {

        }

        public void RequestExitToMenu()
        {
            _saveLoadAggregate.Save();
            BattleExitRequested?.Invoke();
        }
    }
}
