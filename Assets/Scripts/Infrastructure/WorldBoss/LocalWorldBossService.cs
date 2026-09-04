using System;
using System.Collections.Generic;
using Game.Application.Ports;
using Game.Domain.Characters;
using Game.Domain.Common;
using Game.Domain.Runs;

namespace Game.Infrastructure.WorldBoss
{
    /// <summary>
    /// MVP implementation of IWorldBossService: boss HP lives purely in local process memory
    /// per floor, nothing is shared across players. When the "future WorldBossService" feature
    /// happens, a networked implementation of the same port replaces this one - Application use
    /// cases and Presentation don't change.
    /// </summary>
    public sealed class LocalWorldBossService : IWorldBossService
    {
        private readonly Dictionary<int, Boss> _bossesByFloor = new Dictionary<int, Boss>();

        public Boss GetBossForFloor(int floorNumber)
        {
            if (!_bossesByFloor.TryGetValue(floorNumber, out var boss))
            {
                var baseHealth = 500f + floorNumber * 50f;
                var stats = new CharacterStats
                {
                    MaxHealth = baseHealth,
                    CurrentHealth = baseHealth,
                    AttackPower = 15f,
                    Defense = 5f
                };
                boss = new Boss(new ContentId($"boss_floor_{floorNumber}"), new ContentId($"trial_floor_{floorNumber}"), stats);
                _bossesByFloor[floorNumber] = boss;
            }
            return boss;
        }

        public void ReportDamage(ContentId bossId, float damage)
        {
            foreach (var boss in _bossesByFloor.Values)
            {
                if (boss.Id != bossId) continue;
                boss.Stats.CurrentHealth = Math.Max(0f, boss.Stats.CurrentHealth - damage);
                return;
            }
        }
    }
}
