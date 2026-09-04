using Game.Domain.Profile;

namespace Game.Application.Ports
{
    /// <summary>Port for persistence. Application/Domain work with SaveGameData (a plain DTO,
    /// already engine-free) - Infrastructure.Persistence decides *how* it hits disk.</summary>
    public interface ISaveRepository
    {
        bool TryLoad(out SaveGameData data);
        void Save(SaveGameData data);
    }
}
