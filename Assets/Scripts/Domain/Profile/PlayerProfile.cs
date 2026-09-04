using System.Collections.Generic;
using Game.Domain.Base;
using Game.Domain.Common;

namespace Game.Domain.Profile
{
    /// <summary>Everything persistent about one player that isn't tied to a specific run:
    /// unlocks, permanent currency, personal base. This is what SaveGameData is a flattened
    /// snapshot of.</summary>
    public sealed class PlayerProfile
    {
        public string PlayerId { get; }
        public PersonalBase PersonalBase { get; }
        public float PermanentCurrency { get; private set; }

        private readonly List<ContentId> _unlockedCharacterClassIds = new List<ContentId>();
        public IReadOnlyList<ContentId> UnlockedCharacterClassIds => _unlockedCharacterClassIds;

        public PlayerProfile(string playerId, PersonalBase personalBase)
        {
            PlayerId = playerId;
            PersonalBase = personalBase;
        }

        public void UnlockClass(ContentId classId)
        {
            if (!_unlockedCharacterClassIds.Contains(classId))
                _unlockedCharacterClassIds.Add(classId);
        }

        public void AddPermanentCurrency(float amount) => PermanentCurrency += amount;
        public bool TrySpendPermanentCurrency(float amount)
        {
            if (PermanentCurrency < amount) return false;
            PermanentCurrency -= amount;
            return true;
        }
    }
}
