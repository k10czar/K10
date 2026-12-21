#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;

namespace Rogue.KeyZSystem
{
    [NoAutoStaticsCleanup]
    public static class KeyZEditorHooks
    {
        public static Action ClearAllCaches;
        public static Action CachesCleared;
        public static Func<Type, string, IEnumerable<string>> GetAddressableAssetPaths;
    }
}
#endif
