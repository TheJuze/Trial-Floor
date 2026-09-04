using System;

namespace Game.Domain.Profile
{
    /// <summary>
    /// Flat, serialization-friendly snapshot of a PlayerProfile + run-independent progress.
    /// Public fields (not properties) on purpose: this is a DTO consumed by
    /// Infrastructure.Persistence via UnityEngine.JsonUtility, which only serializes fields.
    /// Never pass this into Domain/Application logic directly - map it to/from PlayerProfile
    /// at the Infrastructure boundary (see Infrastructure.Persistence.SaveLoadService).
    /// </summary>
    [Serializable]
    public sealed class SaveGameData
    {
        public int SchemaVersion = 1;
        public string PlayerId;
        public float PermanentCurrency;
        public string[] UnlockedCharacterClassIds;
        public string SelectedCharacterClassId;
        public PersonalBaseBuildingSaveData[] PersonalBaseBuildings;
        public int HighestFloorReached;
    }

    [Serializable]
    public sealed class PersonalBaseBuildingSaveData
    {
        public string BuildingId;
        public int Level;
    }
}
