using Game.Application.Ports;
using Game.Domain.Common;
using Game.Domain.Party;
using Game.Domain.Runs;

namespace Game.Application.UseCases
{
    /// <summary>
    /// Assembles a Party (local player + any connected co-op players + NPCs filling the rest)
    /// and starts a new RunState. This is the orchestration layer: it calls Domain objects and
    /// Application ports, but contains no combat/progression math itself.
    /// </summary>
    public sealed class StartRunUseCase
    {
        private readonly IConfigRepository _configRepository;
        private readonly IPartySessionService _partySessionService;

        public StartRunUseCase(IConfigRepository configRepository, IPartySessionService partySessionService)
        {
            _configRepository = configRepository;
            _partySessionService = partySessionService;
        }

        public RunState Execute(ContentId selectedClassId, ContentId defaultNpcClassId)
        {
            var party = new Party();

            var playerCharacter = _configRepository.CreateCharacter(selectedClassId, new ContentId("local_player"));
            party.Slots[0].AssignPlayer(playerCharacter);

            // MVP: always empty (no real multiplayer yet) - kept here so wiring in a networked
            // IPartySessionService later needs zero changes to this use case.
            var connectedMembers = _partySessionService.GetConnectedPartyMembers();
            for (var i = 0; i < connectedMembers.Count && i + 1 < Party.SlotCount; i++)
                party.Slots[i + 1].AssignPlayer(connectedMembers[i]);

            party.FillEmptySlotsWithNpcs(slotIndex =>
                _configRepository.CreateNpcCompanion(defaultNpcClassId, new ContentId($"npc_slot_{slotIndex}")));

            return new RunState(party);
        }
    }
}
