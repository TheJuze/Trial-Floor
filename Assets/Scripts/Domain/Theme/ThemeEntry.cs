using Game.Domain.Common;

namespace Game.Domain.Theme
{
    /// <summary>
    /// Pure display data for one ContentId - deliberately contains no UnityEngine.Sprite/
    /// AudioClip references (Domain must stay engine-free). IconKey/VisualStyleKey/SoundKey
    /// are themselves just ids that a Content-layer, Unity-aware asset table resolves to real
    /// assets for Presentation. See Content.Theme.ThemeCatalogAsset.
    /// </summary>
    public readonly struct ThemeEntry
    {
        public ContentId Id { get; }
        public string DisplayName { get; }
        public string Description { get; }
        public string LocalizationKey { get; }
        public string IconKey { get; }
        public string VisualStyleKey { get; }
        public string SoundKey { get; }

        public ThemeEntry(
            ContentId id,
            string displayName,
            string description,
            string localizationKey,
            string iconKey,
            string visualStyleKey,
            string soundKey)
        {
            Id = id;
            DisplayName = displayName;
            Description = description;
            LocalizationKey = localizationKey;
            IconKey = iconKey;
            VisualStyleKey = visualStyleKey;
            SoundKey = soundKey;
        }
    }

    /// <summary>Port for resolving ContentId -> display text. Mechanics code never depends on
    /// this; only Presentation (and Application code that needs a name for e.g. a log line)
    /// does.</summary>
    public interface IThemeCatalog
    {
        bool TryGet(ContentId id, out ThemeEntry entry);
    }
}
