using System;
using System.Collections.Generic;
using UnityEngine;
using Game.Domain.Common;
using Game.Domain.Theme;

namespace Game.Content.Theme
{
    [Serializable]
    public sealed class ThemeEntryAsset
    {
        public string stableId;
        public string displayName;
        [TextArea] public string description;
        public string localizationKey;
        public string iconKey;
        public string visualStyleKey;
        public string soundKey;
        [Tooltip("Actual icon asset. Only ever consumed by Presentation - never by Domain/Application.")]
        public Sprite icon;
    }

    /// <summary>
    /// The concrete, Unity-aware side of the Theme layer. Implements the Domain-safe
    /// IThemeCatalog (text only) for Application/Presentation, and separately exposes actual
    /// Sprite assets via TryGetIcon - kept off the interface so Domain/Application can never
    /// accidentally depend on UnityEngine.Sprite. A theme pack is just another one of these
    /// assets (different display names/icons, same stable ids, same mechanics).
    /// </summary>
    [CreateAssetMenu(menuName = "Game/Content/Theme Catalog", fileName = "NewThemeCatalog")]
    public sealed class ThemeCatalogAsset : ScriptableObject, IThemeCatalog
    {
        [SerializeField] private ThemeEntryAsset[] entries;

        private Dictionary<string, ThemeEntryAsset> _lookup;

        private void EnsureLookup()
        {
            if (_lookup != null) return;
            _lookup = new Dictionary<string, ThemeEntryAsset>();
            foreach (var entry in entries)
                _lookup[entry.stableId] = entry;
        }

        public bool TryGet(ContentId id, out ThemeEntry entry)
        {
            EnsureLookup();
            if (_lookup.TryGetValue(id.Value, out var asset))
            {
                entry = new ThemeEntry(
                    id, asset.displayName, asset.description, asset.localizationKey,
                    asset.iconKey, asset.visualStyleKey, asset.soundKey);
                return true;
            }
            entry = default;
            return false;
        }

        public bool TryGetIcon(ContentId id, out Sprite icon)
        {
            EnsureLookup();
            if (_lookup.TryGetValue(id.Value, out var asset) && asset.icon != null)
            {
                icon = asset.icon;
                return true;
            }
            icon = null;
            return false;
        }
    }
}
