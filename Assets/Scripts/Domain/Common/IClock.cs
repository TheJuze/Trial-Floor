using System;

namespace Game.Domain.Common
{
    /// <summary>
    /// Port for "what time is it". Domain/Application never touch DateTime.UtcNow or
    /// UnityEngine.Time directly - they depend on this abstraction so run/AFK/offline-progress
    /// math stays deterministic and testable. Implemented by Infrastructure.Time.SystemClock.
    /// </summary>
    public interface IClock
    {
        DateTimeOffset UtcNow { get; }
    }
}
