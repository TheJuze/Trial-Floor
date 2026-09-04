using System;

namespace Game.Domain.Common
{
    /// <summary>
    /// Stable, human-readable identifier for any piece of content (class, building, talent,
    /// trial scroll, resource, ...). Mechanics only ever operate on ContentId - never on
    /// hardcoded strings or display text. The Theme layer resolves a ContentId to display
    /// data (name, description, icon key). See docs/ARCHITECTURE.md, section "Theme layer".
    /// </summary>
    public readonly struct ContentId : IEquatable<ContentId>
    {
        public static readonly ContentId None = new ContentId(string.Empty);

        public string Value { get; }

        public ContentId(string value)
        {
            Value = value ?? string.Empty;
        }

        public bool IsNone => string.IsNullOrEmpty(Value);

        public bool Equals(ContentId other) => string.Equals(Value, other.Value, StringComparison.Ordinal);
        public override bool Equals(object obj) => obj is ContentId other && Equals(other);
        public override int GetHashCode() => Value?.GetHashCode() ?? 0;
        public override string ToString() => Value;

        public static bool operator ==(ContentId left, ContentId right) => left.Equals(right);
        public static bool operator !=(ContentId left, ContentId right) => !left.Equals(right);
    }
}
