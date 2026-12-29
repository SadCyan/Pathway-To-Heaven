using System.IO;
using UnityEngine;

namespace RogueBoard
{
    public static class SaveSystem
    {
        static string FilePath => Path.Combine(Application.persistentDataPath, "rogueboard.json");

#if UNITY_WEBGL && !UNITY_EDITOR
        // WebGL runs in a sandboxed browser file system:
        // - File.Replace is not available, so writes use Copy + Delete instead.
        // - Saves live in IndexedDB, which may be unavailable (private browsing etc.),
        //   so failures are logged instead of crashing the game.
        public static SaveData Load()
        {
            if (!File.Exists(FilePath)) return new SaveData();
            try
            {
                return JsonUtility.FromJson<SaveData>(File.ReadAllText(FilePath)) ?? new SaveData();
            }
            catch (System.Exception e)
            {
                Debug.LogWarning("[SaveSystem] Could not read save, starting fresh: " + e.Message);
                return new SaveData();
            }
        }

        public static void Save(SaveData data)
        {
            try
            {
                Directory.CreateDirectory(Application.persistentDataPath);
                string temp = FilePath + ".tmp";
                File.WriteAllText(temp, JsonUtility.ToJson(data));
                File.Copy(temp, FilePath, true);
                File.Delete(temp);
            }
            catch (System.Exception e)
            {
                Debug.LogWarning("[SaveSystem] Could not write save: " + e.Message);
            }
        }
#else
        // Mobile and desktop platforms: keep the original atomic save path untouched.
        public static SaveData Load()
        {
            if (!File.Exists(FilePath)) return new SaveData();
            return JsonUtility.FromJson<SaveData>(File.ReadAllText(FilePath));
        }

        public static void Save(SaveData data)
        {
            string temp = FilePath + ".tmp";
            File.WriteAllText(temp, JsonUtility.ToJson(data));
            if (File.Exists(FilePath)) File.Replace(temp, FilePath, null);
            else File.Move(temp, FilePath);
        }
#endif
    }
}
