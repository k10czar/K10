using Rogue.REditor;
using UnityEditor;

namespace Rogue.KeyZSystem
{
    public class HandleKeyBoundSODuplication : AssetModificationProcessor
    {
        private static void OnWillCreateAsset(string path)
        {
            if (!path.EndsWith(".asset")) return;
            EditorApplication.delayCall += () => TryFixDuplication(path);
        }

        private static void TryFixDuplication(string path)
        {
            var type = AssetDatabase.GetMainAssetTypeAtPath(path);
            if (!typeof(KeyZBoundSOBase).IsAssignableFrom(type)) return;

            var keyBound = AssetDatabase.LoadAssetAtPath<KeyZBoundSOBase>(path);
            keyBound.FixNewSOKey();

            EditorUtility.SetDirty(keyBound);
            SkyxGUI.ClearAllCaches();
        }
    }
}