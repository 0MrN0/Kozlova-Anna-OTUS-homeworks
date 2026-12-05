using System;
using System.Collections.Generic;
using Code.Core.Contracts;
using Code.Core.Data;
using Code.Gameplay.InventorySystem.Events;
using Code.Gameplay.InventorySystem.Model;
using Code.Gameplay.Player.View;
using Code.Infrastructure.EventBus;
using Code.Infrastructure.SaveLoad;
using UnityEngine;
using Zenject;
using Object = UnityEngine.Object;
using Random = UnityEngine.Random;

namespace Code.Gameplay.WorldItems
{
    public sealed class WorldItemSpawner : ISaveLoad, IInitializable, IDisposable
    {
        private const float ScatterMinRadius = 0.5f;
        private const float ScatterMaxRadius = 1.5f;

        private readonly List<WorldItemView> _items = new();
        private readonly Dictionary<ItemId, ItemConfig> _configs = new();
        private readonly WorldItemView _prefab;
        private readonly PlayerFacade _player;
        private readonly IEventBus _eventBus;
        private readonly WorldItemsLayoutConfig _layout;
        private readonly ISaveLoadAggregate _saveLoadAggregate;

        public IReadOnlyList<WorldItemView> Items => _items;

        public WorldItemSpawner(
            WorldItemView prefab,
            PlayerFacade player,
            IEventBus eventBus,
            WorldItemsLayoutConfig layout,
            IReadOnlyList<ItemConfig> itemConfigs,
            ISaveLoadAggregate saveLoadAggregate)
        {
            _prefab = prefab;
            _player = player;
            _eventBus = eventBus;
            _layout = layout;
            _saveLoadAggregate = saveLoadAggregate;

            foreach (ItemConfig config in itemConfigs)
            {
                _configs[config.Id] = config;
            }

            _eventBus.Subscribe<ItemDropRequestedEvent>(OnDropRequested);
            _saveLoadAggregate.Register(this);
        }

        public void Initialize()
        {
            if (_saveLoadAggregate.IsNeedLoadGame)
            {
                return;
            }

            foreach (WorldItemsLayoutConfig.Entry entry in _layout.Items)
            {
                Spawn(entry.Item, entry.Position);
            }
        }

        public void Dispose()
        {
            _eventBus.Unsubscribe<ItemDropRequestedEvent>(OnDropRequested);
            _saveLoadAggregate.Unregister(this);
        }

        public void Despawn(WorldItemView view)
        {
            _items.Remove(view);
            Object.Destroy(view.gameObject);
        }

        public void Save(PlayerProgress progress)
        {
            progress.WorldItems.Clear();
            foreach (WorldItemView item in _items)
            {
                progress.WorldItems.Add(new WorldItemProgress
                {
                    Item = item.Id,
                    Position = item.transform.position,
                });
            }
        }

        public void Load(PlayerProgress progress)
        {
            for (int i = _items.Count - 1; i >= 0; i--)
            {
                Despawn(_items[i]);
            }

            foreach (WorldItemProgress record in progress.WorldItems)
            {
                if (_configs.TryGetValue(record.Item, out ItemConfig config))
                {
                    Spawn(config, record.Position);
                }
                else
                {
                    Debug.LogError($"No {nameof(ItemConfig)} for {record.Item}");
                }
            }
        }

        private void OnDropRequested(ItemDropRequestedEvent evt)
        {
            for (int i = 0; i < evt.Count; i++)
            {
                Vector2 offset = Random.insideUnitCircle.normalized *
                                 Random.Range(ScatterMinRadius, ScatterMaxRadius);
                Spawn(evt.Item, (Vector2)_player.transform.position + offset);
            }
        }

        private void Spawn(ItemConfig config, Vector2 position)
        {
            var view = Object.Instantiate(_prefab, position, Quaternion.identity);
            view.Init(config);
            _items.Add(view);
        }
    }
}
