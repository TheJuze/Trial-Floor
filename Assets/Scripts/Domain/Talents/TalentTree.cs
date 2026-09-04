using System.Collections.Generic;
using Game.Domain.Common;

namespace Game.Domain.Talents
{
    /// <summary>Per-character collection of TalentNodes. NPCs get a smaller/simplified tree
    /// at construction time (fewer nodes registered) rather than a different type.</summary>
    public sealed class TalentTree
    {
        private readonly Dictionary<string, TalentNode> _nodes = new Dictionary<string, TalentNode>();

        public IReadOnlyCollection<TalentNode> Nodes => _nodes.Values;

        public TalentNode GetOrCreate(ContentId talentId, int maxRank)
        {
            if (!_nodes.TryGetValue(talentId.Value, out var node))
            {
                node = new TalentNode(talentId, maxRank);
                _nodes[talentId.Value] = node;
            }
            return node;
        }

        public bool TryGet(ContentId talentId, out TalentNode node) => _nodes.TryGetValue(talentId.Value, out node);
    }
}
