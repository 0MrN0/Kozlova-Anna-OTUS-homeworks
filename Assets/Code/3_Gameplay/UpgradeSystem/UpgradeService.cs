using System;
using System.Collections.Generic;
using System.Linq;
using Code.Core.Contracts;
using Code.Core.Data;
using Code.Gameplay.UpgradeSystem.Effects;
using Code.Gameplay.UpgradeSystem.Events;
using Code.Infrastructure.EventBus;
using Code.Infrastructure.SaveLoad;

namespace Code.Gameplay.UpgradeSystem
{
    public sealed class UpgradeService : IUpgradeService, ISaveLoad
    {
        private readonly IReadOnlyList<UpgradeCardConfig> _configs;
        private readonly Dictionary<UpgradeId, Upgrade> _upgrades;
        private readonly Dictionary<UpgradeEffectType, IUpgradeEffect> _effectsByType;
        private readonly ISaveLoadAggregate _saveLoadAggregate;
        private readonly IEventBus _eventBus;
        private readonly Random _random = new();

        public UpgradeService(
            IReadOnlyList<UpgradeCardConfig> configs,
            IUpgradeEffect[] effects,
            ISaveLoadAggregate saveLoadAggregate,
            IEventBus eventBus)
        {
            _configs = configs;
            _saveLoadAggregate = saveLoadAggregate;
            _eventBus = eventBus;
            _effectsByType = effects.ToDictionary(effect => effect.Type);
            _upgrades = configs.ToDictionary(config => config.Id,
                                              config => new Upgrade(config.Id, config.MaxLevel));

            _saveLoadAggregate.Register(this);
        }

        public IReadOnlyList<UpgradeCardConfig> GetOffers(int count)
        {
            List<UpgradeCardConfig> available = _configs
                                                .Where(config => _upgrades[config.Id].CanTakeMore)
                                                .ToList();

            var offers = new List<UpgradeCardConfig>(Math.Min(count, available.Count));
            while (offers.Count < count && available.Count > 0)
            {
                int index = _random.Next(available.Count);
                offers.Add(available[index]);
                available.RemoveAt(index);
            }

            return offers;
        }

        public IReadOnlyList<UpgradeInfo> GetUpgrades() =>
            _configs
            .Select(config => new UpgradeInfo(config.Title, _upgrades[config.Id].Level, config.MaxLevel))
            .ToList();

        public void Apply(UpgradeId id)
        {
            Upgrade upgrade = _upgrades[id];
            upgrade.Take();

            Recalculate(ConfigBy(id).EffectType);

            _saveLoadAggregate.Save();
            _eventBus.RaiseEvent(new UpgradeChangedEvent());
        }

        public int GetLevel(UpgradeId id) => _upgrades[id].Level;

        public void Save(PlayerProgress progress)
        {
            progress.Upgrades.Clear();
            foreach (Upgrade upgrade in _upgrades.Values)
                if (upgrade.Level > 0)
                    progress.Upgrades.Add(new UpgradeProgress { Id = upgrade.Id, Level = upgrade.Level });
        }

        public void Load(PlayerProgress progress)
        {
            foreach (UpgradeProgress saved in progress.Upgrades)
            {
                if (_upgrades.TryGetValue(saved.Id, out Upgrade upgrade))
                {
                    upgrade.Restore(saved.Level);
                }
            }

            RecalculateAll();
            _eventBus.RaiseEvent(new UpgradeChangedEvent());
        }

        private void RecalculateAll()
        {
            foreach (UpgradeEffectType type in _effectsByType.Keys)
                Recalculate(type);
        }

        private void Recalculate(UpgradeEffectType type)
        {
            List<UpgradeContribution> contributions = _configs
                                                      .Where(config => config.EffectType == type)
                                                      .Select(config => new UpgradeContribution(config, _upgrades[config.Id].Level))
                                                      .ToList();

            _effectsByType[type].Recalculate(contributions);
        }

        private UpgradeCardConfig ConfigBy(UpgradeId id) =>
            _configs.First(config => config.Id == id);
    }
}
