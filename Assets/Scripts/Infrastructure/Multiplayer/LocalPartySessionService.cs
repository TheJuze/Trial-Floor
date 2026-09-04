using System;
using System.Collections.Generic;
using Game.Application.Ports;
using Game.Domain.Characters;

namespace Game.Infrastructure.Multiplayer
{
    /// <summary>MVP: no real networking, so "connected party members" is always empty and
    /// every non-local slot gets filled with an NPC. A real networked implementation of
    /// IPartySessionService (Netcode/Photon/etc.) replaces just this class later.</summary>
    public sealed class LocalPartySessionService : IPartySessionService
    {
        public IReadOnlyList<Character> GetConnectedPartyMembers() => Array.Empty<Character>();
    }
}
