using Game.Domain.Common;

namespace Game.Domain.Base
{
    public sealed class PersonalBaseBuilding
    {
        public ContentId Id { get; }
        public int Level { get; private set; }

        public PersonalBaseBuilding(ContentId id, int level = 0)
        {
            Id = id;
            Level = level;
        }

        public void LevelUp() => Level++;
    }
}
