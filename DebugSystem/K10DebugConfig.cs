using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace K10.DebugSystem
{
    [Serializable]
    public class K10DebugConfig
    {
        public const string SaveKey = "K10DebugConfig.json";

        public List<string> log = new();
        public List<string> verbose = new();
        public List<string> visual = new();
        public List<string> inGame = new();
        public List<string> hide = new();

        public EDebugOwnerBehaviour ownerBehaviour = EDebugOwnerBehaviour.Ignore;
        public List<string> validOwners = new();

        public List<string> customFlags = new();
        private HashSet<string> _cachedFlags = new();

        private List<string> GetCorrespondingList(EDebugType debugType) => debugType switch
        {
            EDebugType.Default => log,
            EDebugType.Verbose => verbose,
            EDebugType.Visual => visual,
            EDebugType.InGame => inGame,
            EDebugType.Hide => hide,

            _ => throw new ArgumentOutOfRangeException(nameof(debugType), debugType, null)
        };

        public bool CanDebug(Type categoryType, EDebugType debugType)
        {
            var list = GetCorrespondingList(debugType);
            return list.Contains(categoryType.Name);
        }

        public void ToggleDebug(Type categoryType, EDebugType debugType)
        {
            var list = GetCorrespondingList(debugType);
            var target = categoryType.Name;

            if (!list.Remove(target))
                list.Add(target);

            Save();
        }

        public void SetDebug(Type categoryType, EDebugType debugType, bool value, bool save = true)
        {
            var list = GetCorrespondingList(debugType);
            var target = categoryType.Name;

            if (value)
            {
                if (!list.Contains(target))
                    list.Add(target);
            }
            else list.Remove(target);

            if( save ) Save();
        }

        public void ToggleValidOwner(string target)
        {
            if (string.IsNullOrEmpty(target)) return;

            if (!validOwners.Remove(target))
                validOwners.Add(target);

            Save();
        }

        public void ClearValidOwners()
        {
            validOwners.Clear();
            Save();
        }

        public void ToggleOwnerBehaviour()
        {
            var next = ((int) ownerBehaviour + 1) % Enum.GetValues(typeof(EDebugOwnerBehaviour)).Length;
            ownerBehaviour = (EDebugOwnerBehaviour) next;
            Save();
        }

        public bool CanDebugFlag(string flag) => _cachedFlags.Contains(flag);

        public void ToggleCustomFlag(string flag)
        {
            if (!_cachedFlags.Remove(flag))
            {
                _cachedFlags.Add(flag);
                customFlags.Add(flag);
            }
            else customFlags.Remove(flag);

            Save();
        }

        public void Save()
        {
#if !UNITY_GAMECORE && !MICROSOFT_GDK_SUPPORT
            var path = GetPath();
            FileAdapter.SaveAsUTF8(path, JsonUtility.ToJson(this, true));
#endif
        }

        private static string GetPath() => Path.Combine(FileAdapter.persistentDataPath, SaveKey);

        public static K10DebugConfig Load()
        {
            var path = GetPath();
            K10DebugConfig config;

            if (FileAdapter.Exists(path))
            {
                var file = FileAdapter.ReadAsUTF8(path);
                config = JsonUtility.FromJson<K10DebugConfig>(file);
            }
            else
            {
                config = new K10DebugConfig();
                config.Save();
            }

            config._cachedFlags = new HashSet<string>(config.customFlags);

            return config;
        }
    }
}