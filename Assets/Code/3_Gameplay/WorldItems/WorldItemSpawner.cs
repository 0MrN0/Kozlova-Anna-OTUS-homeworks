using System;
using System.Collections.Generic;
using Code.Gameplay.InventorySystem.Events;
using Code.Gameplay.Player.View;
using Code.Infrastructure.EventBus;
using UnityEngine;
using Object = UnityEngine.Object;
using Random = UnityEngine.Random;

namespace Code.Gameplay.WorldItems
{
    public sealed class WorldItemSpawner : IDisposable
    {
        private const float ScatterMinRadius = 0.5f;
        private const float ScatterMaxRadius = 1.5f;

        private readonly List<WorldItemView> _items = new();
        private readonly WorldItemView _prefab;
        private readonly PlayerFacade _player;
        private readonly IEventBus _eventBus;

        public IReadOnlyList<WorldItemView> Items => _items;

        public WorldItemSpawner(
            WorldItemView prefab,
            PlayerFacade player,
            IEventBus eventBus)
        {
            _prefab = prefab;
            _player = player;
            _eventBus = eventBus;

            _eventBus.Subscribe<ItemDropRequestedEvent>(OnDropRequested);
        }

        public void Dispose()
        {
            _eventBus.Unsubscribe<ItemDropRequestedEvent>(OnDropRequested);
        }

        public void Despawn(WorldItemView view)
        {
            _items.Remove(view);
            Object.Destroy(view.gameObject);
        }

        private void OnDropRequested(ItemDropRequestedEvent evt)
        {
            for (int i = 0; i < evt.Count; i++)
            {
                Vector2 offset = Random.insideUnitCircle.normalized *
                                 Random.Range(ScatterMinRadius, ScatterMaxRadius);
                var view = Object.Instantiate(
                    _prefab,
                    (Vector2)_player.transform.position + offset,
                    Quaternion.identity);
                view.Init(evt.Item);
                _items.Add(view);
            }
        }
    }
}
