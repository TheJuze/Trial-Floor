using Game.Domain.Characters;

namespace Game.Domain.Party
{
    /// <summary>
    /// One of the 4 fixed party slots. Deliberately stores "a Character + is it player
    /// controlled", not a Player/Npc union type - this is the seam future real multiplayer
    /// slots in for (see IPartySessionService): a slot doesn't care whether the Character
    /// behind it is local, an NPC, or a networked peer.
    /// </summary>
    public sealed class PartySlot
    {
        public int Index { get; }
        public Character Occupant { get; private set; }
        public bool IsPlayerControlled { get; private set; }
        public float EfficiencyMultiplier { get; private set; } = 1f;

        public PartySlot(int index)
        {
            Index = index;
        }

        public bool IsEmpty => Occupant == null;

        public void AssignPlayer(Character character)
        {
            Occupant = character;
            IsPlayerControlled = true;
            EfficiencyMultiplier = 1f;
        }

        public void AssignNpc(NpcCompanion npc)
        {
            Occupant = npc.Character;
            IsPlayerControlled = false;
            EfficiencyMultiplier = npc.EfficiencyMultiplier;
        }

        public void Clear()
        {
            Occupant = null;
            IsPlayerControlled = false;
            EfficiencyMultiplier = 1f;
        }
    }
}
