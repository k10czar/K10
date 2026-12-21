using System;
using System.Collections.Generic;
using System.Linq;
using Rogue.Helpers;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Rogue.KeyZSystem
{
    public static class KeyZLib
    {
        public static U Fetch<T,U>(this IEnumerable<U> list, T target) where U : class, IKeyBound<T>
            => list.FirstOrDefault(fetchable => fetchable != null && Equals(fetchable.Key, target));

        public static int FetchIndex<T,U>(this IEnumerable<U> list, T target) where U : class, IKeyBound<T>
        {
            var index = 0;
            foreach (var fetchable in list)
            {
                if (Equals(fetchable.Key, target))
                    return index;

                index++;
            }

            return -1;
        }

        public static U FetchMaskable<T,U>(this IEnumerable<U> list, T target)
            where U : class, IKeyBound<T>
            where T : unmanaged, Enum
        {
            var targetValue = Convert.ToInt32(target);

            foreach (var candidate in list)
            {
                if (candidate.Key.Is(targetValue))
                    return candidate;
            }

            return null;
        }

        public static Dictionary<T,U> ToDict<T,U>(this IEnumerable<U> list) where U : class, IKeyBound<T>
            => list.ToDictionary(entry => entry.Key, entry => entry);

        public static List<T> Override<T, U>(this List<T> source, List<T> added, List<int> removedIndexes) where T : class, IKeyBound<U>
        {
            if (added.Count == 0 && removedIndexes.Count == 0) return source;

            var expectedCount = source.Count + added.Count - removedIndexes.Count;
            var result = new List<T>(expectedCount);

            for (var index = 0; index < source.Count; index++)
            {
                if (removedIndexes.Contains(index)) continue;
                result.Add(source[index]);
            }

            foreach (var newEntry in added)
                result.Add(newEntry);

            Debug.Assert(expectedCount == result.Count, $"Overrides expected count mismatch!");

            return result;
        }

        public static List<T> Override<T, U>(this List<T> source, List<T> added, List<U> removedKeys, Object sourceObj) where T : class, IKeyBound<U>
        {
            if (added.Count == 0 && removedKeys.Count == 0)
                return source;

            var targetCount = Mathf.Max(source.Count + added.Count - removedKeys.Count, 0);
            var result = new List<T>(targetCount);

            for (var index = 0; index < source.Count; index++)
            {
                var entry = source[index];
                if (entry == null || removedKeys.Contains(entry.Key)) continue;

                result.Add(entry);
            }

            foreach (var newEntry in added)
                result.Add(newEntry);

            #if UNITY_EDITOR

            if (targetCount != result.Count)
            {
                Debug.LogError($"{sourceObj} Overrides expected count mismatch!", sourceObj);

                if (!Application.isPlaying)
                {
                    if (sourceObj == null)
                    {
                        KeyZEditorHooks.ClearAllCaches();
                        return new List<T>();
                    }

                    UnityEditor.Undo.RecordObject(sourceObj, "Fix overrides");

                    for (var index = removedKeys.Count - 1; index >= 0; index--)
                    {
                        var key = removedKeys[index];
                        var existing = source.Find(entry => Equals(key, entry.Key));
                        if (existing != null) continue;

                        removedKeys.RemoveAt(index);
                    }

                    UnityEditor.EditorUtility.SetDirty(sourceObj);
                }
            }

            #endif

            return result;
        }
    }
}