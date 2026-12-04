using System;
using Code.Gameplay.InventorySystem;
using Code.Gameplay.Player.View;
using Code.Infrastructure.Inputs;
using UnityEngine;

namespace Code.Gameplay.WorldItems
{
    public sealed class ItemPickupController : IDisposable
    {
        private readonly IInputService _inputService;
        private readonly WorldItemSpawner _spawner;
        private readonly InventoryService _inventory;
        private readonly PlayerFacade _player;

        public ItemPickupController(
            IInputService inputService,
            WorldItemSpawner spawner,
            InventoryService inventory,
            PlayerFacade player)
        {
            _inputService = inputService;
            _spawner = spawner;
            _inventory = inventory;
            _player = player;

            _inputService.InteractKeyPressed += OnInteract;
        }

        public void Dispose()
        {
            _inputService.InteractKeyPressed -= OnInteract;
        }

        private void OnInteract()
        {
            WorldItemView nearest = null;
            float bestDistance = float.MaxValue;
            Vector2 playerPosition = _player.transform.position;

            foreach (WorldItemView item in _spawner.Items)
            {
                if (!item.IsPlayerInRange) continue;

                float distance = ((Vector2)item.transform.position - playerPosition).sqrMagnitude;
                if (distance < bestDistance)
                {
                    bestDistance = distance;
                    nearest = item;
                }
            }

            if (nearest == null) return;

            if (_inventory.TryAddItem(nearest.Id))
            {
                _spawner.Despawn(nearest);
            }
            else
            {
                nearest.FlashRed();
            }
        }
    }
}
