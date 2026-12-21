using System.Collections;
using System.Collections.Generic;
using K10;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
#endif

namespace Rogue.KeyZSystem
{
    [NoAutoStaticsCleanup]
    public abstract class KeyZBoundCollection<T> where T : IKeyZBoundSOData
    {
        private static readonly Dictionary<KeyZ, T> _allItems = new();
        private static List<T> _customItems;

        public static bool TryGet(KeyZ target, out T data) => _allItems.TryGetValue(target, out data);

        public static T Get(KeyZ target)
        {
            #if UNITY_EDITOR
            if (_allItems.TryGetValue(target, out var data))
                return data;

            Debug.LogError($"Failed to find {typeof(T).Name} with key {target}");
            return default;
            #else
            return _allItems.GetValueOrDefault(target);
            #endif
        }

        public static IEnumerable<T> All => _allItems.Values;

        public static bool IsLoading => _loading.IsLocked;
        public static bool HasLoadedItems() => _allItems.Count > 0;

        private static readonly Semaphore _loading = new();

        public static readonly EventSlot FinishedLoading = new();

        private static readonly Dictionary<KeyZBoundCollectionSO<T>, KeyZBoundCollectionHandler<T>> _collectionHandlers = new();

        public static Coroutine Load(KeyZBoundCollectionSO<T> collectionSO, bool force = false)
        {
            if (!_collectionHandlers.TryGetValue(collectionSO, out var handler))
            {
                handler = new KeyZBoundCollectionHandler<T>(collectionSO);
                _collectionHandlers.Add(collectionSO, handler);
            }

            #if UNITY_EDITOR
            collectionSO.EditorOnlyHandler = handler;
            #endif

            if (!force && handler.IsInitialized) return null;

            if (force && handler.loadCoroutine != null)
            {
                ExternalCoroutine.Stop(handler.loadCoroutine);
                handler.Release();
            }

            #if UNITY_EDITOR
            if (!Application.isPlaying)
            {
                handler.EditorTimeLoad();
                HandleLoadedSOs(handler);
                if (!IsLoading) FinishedLoading.Trigger();

                return null;
            }
            #endif

            if (handler.loadCoroutine != null)
                return handler.loadCoroutine;

            handler.loadCoroutine = ExternalCoroutine.Play(ReallyLoad(handler));
            return handler.loadCoroutine;
        }

        private static IEnumerator ReallyLoad(KeyZBoundCollectionHandler<T> handler)
        {
            _loading.Block(handler);

            yield return handler.Load();

            HandleLoadedSOs(handler);

            _loading.Release(handler);

            if (!IsLoading) FinishedLoading.Trigger();
        }

        private static void HandleLoadedSOs(KeyZBoundCollectionHandler<T> handler)
        {
            foreach (var entry in handler.mySources)
            {
                #if UNITY_EDITOR
                if (_allItems.TryGetValue(entry.Key, out var existing))
                    Debug.LogError($"SOs sharing same key! {entry.name} <> {existing}", entry);
                #endif

                _allItems[entry.Key] = entry.Data;
            }

            handler.SetupLoadedSOs();
        }

        public static void RegisterCustomItem(T customItem)
        {
            _customItems ??= new List<T>();
            _customItems.Add(customItem);
            _allItems.Add(customItem.Key, customItem);
        }

        public static void ReleaseCustomItem(T customItem)
        {
            _customItems.Remove(customItem);
            _allItems.Remove(customItem.Key);
        }

        public static void ReleaseCustomItems()
        {
            if (_customItems == null) return;

            foreach (var entry in _customItems)
                _allItems.Remove(entry.Key);

            _customItems.Clear();
        }

        public static void Release(KeyZBoundCollectionSO<T> collectionSO)
        {
            if (!_collectionHandlers.TryGetValue(collectionSO, out var handler))
                return;

            foreach (var entry in handler.mySources)
                _allItems.Remove(entry.Key);

            handler.Release();

            #if UNITY_EDITOR
            collectionSO.EditorOnlyHandler = null;
            #endif
        }

        public static void ReleaseAll()
        {
            _allItems.Clear();
            _customItems?.Clear();

            foreach (var (so, handler) in _collectionHandlers)
            {
                handler.Release();

                #if UNITY_EDITOR
                so.EditorOnlyHandler = null;
                #endif
            }
        }
        public static bool IsLoaded(KeyZ key) => _allItems.ContainsKey(key);

        #if UNITY_EDITOR

        private static IKeyZBoundSOData GenericGet(KeyZ target) => _allItems[target];

        public static KeyZBoundCollectionCapsule GetCapsule() => new()
        {
            HasLoadedItems = HasLoadedItems,
            IsLoaded = IsLoaded,
            Get = GenericGet,
        };

        #region Domain Reload

        private static void ReleaseAllIfNotPlaying()
        {
            if (Application.isPlaying) return;
            ReleaseAll();
        }

        protected static void InternalEditorInitialization()
        {
            KeyZEditorHooks.CachesCleared -= ReleaseAllIfNotPlaying;
            KeyZEditorHooks.CachesCleared += ReleaseAllIfNotPlaying;

            EditorApplication.playModeStateChanged -= OnPlayModeStateChanged;
            EditorApplication.playModeStateChanged += OnPlayModeStateChanged;
        }

        private static void OnPlayModeStateChanged(PlayModeStateChange change)
        {
            if (change is PlayModeStateChange.ExitingEditMode or PlayModeStateChange.ExitingPlayMode)
                ResetStatics();
        }

        protected static void ResetStatics()
        {
            ReleaseAll();

            _collectionHandlers.Clear();
            _loading.ClearLocks();
            FinishedLoading.Clear();
        }

        #endregion

        #endif
    }
}