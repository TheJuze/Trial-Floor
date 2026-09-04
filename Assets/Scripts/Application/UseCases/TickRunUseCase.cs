using System.Collections.Generic;
using Game.Domain.Characters;
using Game.Domain.Runs;

namespace Game.Application.UseCases
{
    /// <summary>
    /// Advances one simulation tick (called every frame in online play, and in a fast-forward
    /// loop for offline-progress). Deliberately thin for the vertical slice: it ticks ability
    /// cooldowns; actual auto-attack resolution (CombatMath.CalculateDamage per alive
    /// party-member/enemy pair) plugs in here once FloorGenerationSystem exists to produce
    /// FloorState.Enemies. See docs/ARCHITECTURE.md, "Systems / Services" for the full list.
    /// </summary>
    public sealed class TickRunUseCase
    {
        public void Execute(
            RunState runState,
            FloorState floorState,
            float deltaSeconds,
            IReadOnlyDictionary<string, AbilityCooldown[]> cooldownsByCharacterInstanceId)
        {
            foreach (var slot in runState.Party.Slots)
            {
                if (slot.IsEmpty || !slot.Occupant.IsAlive) continue;
                if (!cooldownsByCharacterInstanceId.TryGetValue(slot.Occupant.InstanceId.Value, out var cooldowns)) continue;

                foreach (var cooldown in cooldowns)
                    cooldown.Tick(deltaSeconds);
            }

            // TODO(vertical slice step "Экран боя" / "Автобой"): resolve combat here via
            // Domain.Combat.CombatMath against floorState.Enemies / floorState.Boss, and call
            // runState.AdvanceFloor() once floorState.IsCleared.
        }
    }
}
