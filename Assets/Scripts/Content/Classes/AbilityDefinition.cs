using System;

namespace Game.Content.Classes
{
    /// <summary>Inline (non-asset) ability data embedded in a CharacterClassDefinition. Split
    /// into its own ScriptableObject later if abilities need to be shared/reused across classes.</summary>
    [Serializable]
    public sealed class AbilityDefinition
    {
        public string stableId;
        public float cooldownSeconds = 5f;
        public float power = 10f;
    }
}
