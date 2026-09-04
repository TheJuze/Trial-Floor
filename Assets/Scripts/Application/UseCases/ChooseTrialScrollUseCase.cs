using System.Collections.Generic;
using Game.Application.Ports;
using Game.Domain.Common;
using Game.Domain.Runs;
using Game.Domain.Trials;

namespace Game.Application.UseCases
{
    public sealed class ChooseTrialScrollUseCase
    {
        private readonly IConfigRepository _configRepository;

        public ChooseTrialScrollUseCase(IConfigRepository configRepository)
        {
            _configRepository = configRepository;
        }

        public TrialScroll Execute(RunState runState, ContentId scrollId)
        {
            var scroll = _configRepository.GetTrialScroll(scrollId);
            runState.ApplyTrialScroll(scrollId);
            return scroll;
        }

        /// <summary>AFK/offline fallback: use the preferred id if it's still an option this
        /// floor, otherwise the first available choice (per the design doc's auto-choice rule).</summary>
        public ContentId ResolveAutoChoice(IReadOnlyList<ContentId> choices, ContentId? preferredScrollId)
        {
            if (preferredScrollId.HasValue)
            {
                foreach (var id in choices)
                    if (id == preferredScrollId.Value)
                        return id;
            }
            return choices.Count > 0 ? choices[0] : ContentId.None;
        }
    }
}
