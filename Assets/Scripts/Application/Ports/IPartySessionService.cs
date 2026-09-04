using System.Collections.Generic;
using Game.Domain.Characters;

namespace Game.Application.Ports
{
    /// <summary>
    /// Port for "who else is in my party right now". MVP backs this with
    /// Infrastructure.Multiplayer.LocalPartySessionService, which always returns an empty list
    /// (solo + NPCs only - no real networking in the MVP). A future networked implementation
    /// slots in behind the same interface, and Party/PartySlot/StartRunUseCase don't change.
    /// </summary>
    public interface IPartySessionService
    {
        IReadOnlyList<Character> GetConnectedPartyMembers();
    }
}
