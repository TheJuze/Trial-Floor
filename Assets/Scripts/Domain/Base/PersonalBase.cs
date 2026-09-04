using System.Collections.Generic;
using Game.Domain.Common;

namespace Game.Domain.Base
{
    /// <summary>Solo/personal progression. PersonalBaseValue tracks the not-yet-converted part
    /// used by Sect.ConvertPersonalBaseToInitialContribution when the player first joins a
    /// sect (solo -> co-op transition, see docs/ARCHITECTURE.md).</summary>
    public sealed class PersonalBase
    {
        private readonly Dictionary<string, PersonalBaseBuilding> _buildings = new Dictionary<string, PersonalBaseBuilding>();

        public IReadOnlyCollection<PersonalBaseBuilding> Buildings => _buildings.Values;
        public float PersonalBaseValue { get; private set; }

        public PersonalBaseBuilding GetOrCreateBuilding(ContentId id)
        {
            if (!_buildings.TryGetValue(id.Value, out var building))
            {
                building = new PersonalBaseBuilding(id);
                _buildings[id.Value] = building;
            }
            return building;
        }

        public void AddValue(float amount) => PersonalBaseValue += amount;

        /// <summary>Zeroes out and returns the currently-accrued, not-yet-converted value -
        /// only the new part is ever double counted into a Sect, per the design doc.</summary>
        public float ConsumeValueForSectContribution()
        {
            var value = PersonalBaseValue;
            PersonalBaseValue = 0f;
            return value;
        }
    }
}
