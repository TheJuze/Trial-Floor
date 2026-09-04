using System;
using System.Collections.Generic;
using System.Linq;

namespace Game.Domain.Party
{
    /// <summary>Always exactly 4 slots. Empty slots are filled with NPCs before a run starts.</summary>
    public sealed class Party
    {
        public const int SlotCount = 4;

        private readonly PartySlot[] _slots;

        public IReadOnlyList<PartySlot> Slots => _slots;

        public Party()
        {
            _slots = new PartySlot[SlotCount];
            for (var i = 0; i < SlotCount; i++)
                _slots[i] = new PartySlot(i);
        }

        public void FillEmptySlotsWithNpcs(Func<int, NpcCompanion> npcFactory)
        {
            foreach (var slot in _slots)
            {
                if (slot.IsEmpty)
                    slot.AssignNpc(npcFactory(slot.Index));
            }
        }

        public int PlayerCount => _slots.Count(s => s.IsPlayerControlled);

        public bool IsWiped => _slots.All(s => s.IsEmpty || !s.Occupant.IsAlive);
    }
}
