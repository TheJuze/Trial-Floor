using System.IO;
using Game.Application.Ports;
using Game.Domain.Profile;

namespace Game.Infrastructure.Persistence
{
    /// <summary>
    /// Local JSON save/load via UnityEngine.JsonUtility. Note the naming trap: this file is in
    /// namespace Game.Infrastructure.* (our "Infrastructure" layer) but calls into
    /// UnityEngine.Application.persistentDataPath (Unity's own "Application" class) - fully
    /// qualified below on purpose so it never collides with our own Game.Application layer.
    /// </summary>
    public sealed class JsonFileSaveRepository : ISaveRepository
    {
        private readonly string _filePath;

        public JsonFileSaveRepository(string fileName = "save.json")
        {
            _filePath = Path.Combine(UnityEngine.Application.persistentDataPath, fileName);
        }

        public bool TryLoad(out SaveGameData data)
        {
            if (!File.Exists(_filePath))
            {
                data = null;
                return false;
            }

            var json = File.ReadAllText(_filePath);
            data = UnityEngine.JsonUtility.FromJson<SaveGameData>(json);
            return data != null;
        }

        public void Save(SaveGameData data)
        {
            var json = UnityEngine.JsonUtility.ToJson(data, true);
            File.WriteAllText(_filePath, json);
        }
    }
}
