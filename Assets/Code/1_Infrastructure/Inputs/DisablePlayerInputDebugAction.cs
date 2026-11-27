using UnityEngine;
using Zenject;

namespace Code.Infrastructure.Inputs
{
    public sealed class DisablePlayerInputDebugAction : MonoBehaviour
    {
        private IInputService _inputService;

        [Inject]
        public void Construct(IInputService inputService)
        {
            _inputService = inputService;
        }

        [ContextMenu("Switch Player Input")]
        public void SwitchPlayerInput()
        {
            if (!Application.isPlaying)
            {
                Debug.LogWarning($"{nameof(DisablePlayerInputDebugAction)} works only in play mode.");
                return;
            }

            if (_inputService.IsPlayerInputMapEnabled())
            {
                _inputService.DisablePlayerInputMap();
            } 
            else
            {
                _inputService.EnablePlayerInputMap();    
            }
        }
    }
}