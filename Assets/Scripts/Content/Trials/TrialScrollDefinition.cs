using System;
using UnityEngine;
using Game.Domain.Trials;

namespace Game.Content.Trials
{
    [Serializable]
    public sealed class TrialModifierDefinition
    {
        public string statId;
        public ModifierTarget target;
        public float multiplier = 1f;
    }

    [CreateAssetMenu(menuName = "Game/Content/Trial Scroll", fileName = "NewTrialScroll")]
    public sealed class TrialScrollDefinition : ScriptableObject
    {
        [SerializeField] private string stableId;
        [SerializeField] private TrialModifierDefinition[] modifiers;

        public string StableId => stableId;
        public TrialModifierDefinition[] Modifiers => modifiers;
    }
}
