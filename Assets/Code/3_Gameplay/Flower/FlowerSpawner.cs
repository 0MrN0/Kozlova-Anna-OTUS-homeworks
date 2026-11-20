using System.Collections.Generic;
using Code.Core.Contracts;
using Code.Core.Data;
using Code.Gameplay.LevelField;
using Code.Infrastructure.SaveLoad;
using UnityEngine;
using Zenject;

namespace Code.Gameplay.Flower
{
    public sealed class FlowerSpawner : IInitializable
    {
        private readonly IFactory<Vector3, FlowerConfig, Flower> _flowerFactory;
        private readonly GameField _gameField;
        private readonly FlowerConfig[] _configs;
        private readonly BattleBalanceConfig _balanceConfig;
        private readonly IProgressService _progressService;
        private readonly ISaveLoadAggregate _saveLoadAggregate;

        private readonly List<Flower> _activeFlowers = new();

        public FlowerSpawner(IFactory<Vector3, FlowerConfig, Flower> flowerFactory,
                              GameField gameField,
                              FlowerConfig[] configs,
                              BattleBalanceConfig balanceConfig,
                              IProgressService progressService,
                              ISaveLoadAggregate saveLoadAggregate)
        {
            _flowerFactory = flowerFactory;
            _gameField = gameField;
            _configs = configs;
            _balanceConfig = balanceConfig;
            _progressService = progressService;
            _saveLoadAggregate = saveLoadAggregate;
        }

        public void Initialize()
        {
            if (!_saveLoadAggregate.IsNeedLoadGame)
                GenerateRandomFlowerData();

            SpawnFromProgress();
        }

        public void Respawn()
        {
            foreach (Flower flower in _activeFlowers.ToArray())
                flower.Despawn();

            _progressService.Progress.Flowers.Clear();
            GenerateRandomFlowerData();
            SpawnFromProgress();
        }

        private void SpawnFromProgress()
        {
            foreach (FlowerProgress data in _progressService.Progress.Flowers)
            {
                Flower flower = _flowerFactory.Create(data.Position, FindConfig(data.ConfigId));
                _activeFlowers.Add(flower);
                flower.Pickupped += OnFlowerFinished;
                flower.Despawned += OnFlowerFinished;
            }
        }

        private void OnFlowerFinished(ISaveLoad saveLoad)
        {
            var flower = (Flower)saveLoad;
            flower.Pickupped -= OnFlowerFinished;
            flower.Despawned -= OnFlowerFinished;
            _activeFlowers.Remove(flower);
        }

        private void GenerateRandomFlowerData()
        {
            for (int i = 0; i < _balanceConfig.FlowersPerSpawn; i++)
            {
                FlowerConfig config = _configs[Random.Range(0, _configs.Length)];
                _progressService.Progress.Flowers.Add(new FlowerProgress
                {
                    ConfigId = config.ConfigId,
                    Position = GetRandomPosition()
                });
            }
        }

        private FlowerConfig FindConfig(string id)
        {
            FlowerConfig config = _configs[0];
            foreach (var c in _configs)
            {
                if (c.ConfigId == id)
                {
                    config = c;
                    break;
                }
            }

            return config;
        }

        private Vector3 GetRandomPosition()
        {
            float halfWidth = _gameField.Width * 0.5f;
            float halfHeight = _gameField.Height * 0.5f;

            float x = Random.Range(-halfWidth, halfWidth);
            float y = Random.Range(-halfHeight, halfHeight);

            return _gameField.transform.position + new Vector3(x, y, 0f);
        }
    }
}
