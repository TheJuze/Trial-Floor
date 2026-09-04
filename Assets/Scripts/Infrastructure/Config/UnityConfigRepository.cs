using System.Collections.Generic;
using System.Linq;
using Game.Application.Ports;
using Game.Content.Classes;
using Game.Content.SectBuildings;
using Game.Content.Trials;
using Game.Domain.Characters;
using Game.Domain.Common;
using Game.Domain.Party;
using Game.Domain.Talents;
using Game.Domain.Trials;

namespace Game.Infrastructure.Config
{
    /// <summary>
    /// IConfigRepository implementation backed by Game.Content ScriptableObjects. Built once
    /// at startup (see Presentation.Bootstrap.GameCompositionRoot) from Inspector-assigned
    /// definition arrays. This is the only place Domain data and Content ScriptableObjects
    /// meet - Domain/Application never see a *Definition type.
    /// </summary>
    public sealed class UnityConfigRepository : IConfigRepository
    {
        private readonly Dictionary<string, CharacterClassDefinition> _classes;
        private readonly Dictionary<string, TrialScrollDefinition> _trialScrolls;
        private readonly Dictionary<string, SectBuildingDefinition> _sectBuildings;

        public UnityConfigRepository(
            IEnumerable<CharacterClassDefinition> classDefinitions,
            IEnumerable<TrialScrollDefinition> trialScrollDefinitions,
            IEnumerable<SectBuildingDefinition> sectBuildingDefinitions)
        {
            _classes = classDefinitions.ToDictionary(d => d.StableId);
            _trialScrolls = trialScrollDefinitions.ToDictionary(d => d.StableId);
            _sectBuildings = sectBuildingDefinitions.ToDictionary(d => d.StableId);
        }

        public Character CreateCharacter(ContentId classId, ContentId instanceId)
        {
            var def = _classes[classId.Value];

            var stats = new CharacterStats
            {
                MaxHealth = def.MaxHealth,
                CurrentHealth = def.MaxHealth,
                AttackPower = def.AttackPower,
                Defense = def.Defense,
                HealPower = def.HealPower
            };

            var abilities = def.Abilities
                .Select(a => new Ability(new ContentId(a.stableId), a.cooldownSeconds, a.power))
                .ToArray();

            var characterClass = new CharacterClass(classId, def.Role);

            return new Character(instanceId, characterClass, stats, abilities, new TalentTree());
        }

        public NpcCompanion CreateNpcCompanion(ContentId classId, ContentId instanceId)
            => new NpcCompanion(CreateCharacter(classId, instanceId));

        public TrialScroll GetTrialScroll(ContentId scrollId)
        {
            var def = _trialScrolls[scrollId.Value];
            var modifiers = def.Modifiers
                .Select(m => new TrialModifier(new ContentId(m.statId), m.target, m.multiplier))
                .ToList();
            return new TrialScroll(scrollId, modifiers);
        }

        public IReadOnlyList<ContentId> GetTrialScrollChoicesForFloor(int floorNumber)
        {
            // MVP: every configured scroll is a candidate on every Trial Floor. Replace with a
            // per-floor curated list once there are more than a handful of scrolls.
            return _trialScrolls.Keys.Select(k => new ContentId(k)).ToList();
        }

        public SectBuildingTemplate GetSectBuildingTemplate(ContentId buildingId)
        {
            var def = _sectBuildings[buildingId.Value];
            return new SectBuildingTemplate(buildingId, def.BaseCost, def.GrowthRate);
        }
    }
}
