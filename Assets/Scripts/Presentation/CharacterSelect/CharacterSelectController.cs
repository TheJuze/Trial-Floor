using UnityEngine;
using Game.Domain.Common;

namespace Game.Presentation.CharacterSelect
{
    /// <summary>
    /// Adapter for the first screen: reacts to a UI button click, calls into StartRunUseCase,
    /// hands the resulting RunState off to the battle scene. No business logic here - just
    /// input -> use case -> scene/UI transition, per rule #3 in the design doc.
    /// </summary>
    public sealed class CharacterSelectController : MonoBehaviour
    {
        private Bootstrap.GameCompositionRoot _root;

        public void Construct(Bootstrap.GameCompositionRoot root)
        {
            _root = root;
        }

        /// <summary>Wired to each class button's OnClick in the Inspector.</summary>
        public void OnClassSelected(string classStableId)
        {
            var runState = _root.StartRunUseCase.Execute(
                new ContentId(classStableId),
                new ContentId("class_sword_cultivator")); // MVP: fixed default NPC filler class

            // TODO(vertical slice step "Экран боя"): hand runState to the battle
            // scene/controller (e.g. via a scene-load service + Combat.BattleController).
        }
    }
}
