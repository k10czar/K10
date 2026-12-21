using System;
using System.Collections.Generic;
using System.Linq;
using Rogue.REditor;
using UnityEditor;
using UnityEditor.AddressableAssets;
using UnityEditor.AddressableAssets.Settings;
using UnityEngine;

namespace Rogue.KeyZSystem.REditor
{
    [InitializeOnLoad]
    public static class KeyZEditorHooksSetup
    {
        static KeyZEditorHooksSetup()
        {
            KeyZEditorHooks.ClearAllCaches = SkyxGUI.ClearAllCaches;
            KeyZEditorHooks.GetAddressableAssetPaths = GetAddressableAssetPaths;

            SkyxGUI.CachesCleared -= OnCachesCleared;
            SkyxGUI.CachesCleared += OnCachesCleared;
        }

        private static void OnCachesCleared() => KeyZEditorHooks.CachesCleared?.Invoke();

        private static IEnumerable<string> GetAddressableAssetPaths(Type targetType, string label)
        {
            var settings = AddressableAssetSettingsDefaultObject.Settings;
            if (settings == null)
            {
                Debug.LogError("No Addressable settings found.");
                return Array.Empty<string>();
            }

            var allEntries = new List<AddressableAssetEntry>();
            settings.GetAllAssets(allEntries, false, _ => true, entry => entry.MainAssetType.InheritsOrImplements(targetType) && entry.labels.Contains(label));

            return allEntries.Select(entry => entry.AssetPath);
        }
    }
}
