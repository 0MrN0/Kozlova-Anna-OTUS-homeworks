using UnityEngine;
using System;
using UnityEngine.InputSystem;

namespace Code.Infrastructure.Inputs
{

    public sealed class InputService : IInputService, IDisposable
    {
        public InputActionAsset Actions => _actions.asset;
        public InputActions.UIActions UI => _actions.UI;

        public event Action<Vector2> MoveKeyPressed;
        public event Action MoveKeyReleased;
        public event Action InventoryKeyPressed;
        public event Action InteractKeyPressed;

        private readonly InputActions _actions;

        public InputService()
        {
            _actions = new();
            Subscribe();
            _actions.UI.Enable();
        }

        public void EnablePlayerInputMap()
        {
            _actions.Player.Enable();
        }

        public void DisablePlayerInputMap()
        {
            _actions.Player.Disable();
        }

        public bool IsPlayerInputMapEnabled()
        {
            return _actions.Player.enabled;
        }

        public void Dispose()
        {
            Unsubscribe();
            _actions.Dispose();
        }

        private void Unsubscribe()
        {
            _actions.Player.Move.performed -= MovePerformed;
            _actions.Player.Move.canceled -= MoveCanceled;
            _actions.Player.Interact.performed -= InteractPerformed;

            _actions.UI.Inventory.performed -= InventoryPerformed;
        }

        private void Subscribe()
        {
            _actions.Player.Move.performed += MovePerformed;
            _actions.Player.Move.canceled += MoveCanceled;
            _actions.Player.Interact.performed += InteractPerformed;
            
            _actions.UI.Inventory.performed += InventoryPerformed;
        }

        private void InventoryPerformed(InputAction.CallbackContext context)
        {
            InventoryKeyPressed?.Invoke();
        }

        private void InteractPerformed(InputAction.CallbackContext context)
        {
            InteractKeyPressed?.Invoke();
        }

        private void MoveCanceled(InputAction.CallbackContext context)
        {
            MoveKeyReleased?.Invoke();
        }

        private void MovePerformed(InputAction.CallbackContext ctx)
        {
            MoveKeyPressed?.Invoke(ctx.ReadValue<Vector2>());
        }
    }
}