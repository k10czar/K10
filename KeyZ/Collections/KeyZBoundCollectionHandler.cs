using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

#if UNITY_EDITOR
using UnityEditor;
#endif

namespace Rogue.KeyZSystem
{
    [NoAutoStaticsCleanup]
    public class KeyZBoundCollectionHandler<T> where T : IKeyZBound
    {
        private readonly KeyZBoundCollectionSO<T> _source;

        public readonly List<KeyZBoundSO<T>> mySources = new();
        public Coroutine loadCoroutine;

        private AsyncOperationHandle<IList<KeyZBoundSO<T>>> _loadHandle;

        public bool IsInitialized { get; private set; }

        private string AddressablesLabel => _source.AddressablesLabel.labelString;

        public IEnumerator Load()
        {
            _loadHandle = Addressables.LoadAssetsAsync<KeyZBoundSO<T>>(AddressablesLabel, null, Addressables.MergeMode.Union, false);

            yield return _loadHandle;

            if (_loadHandle.Status != AsyncOperationStatus.Succeeded)
            {
                Debug.LogError($"Failed to load assets! {_loadHandle.OperationException}", _source);
                yield break;
            }

            foreach (var entry in _loadHandle.Result)
            {
                try
                {
                    mySources.Add(entry);
                }
                catch (Exception exception)
                {
                    Debug.LogError($"Failed to track SO: {entry.name}", entry);
                    Debug.LogException(exception);
                }
            }

            loadCoroutine = null;
        }

        public void SetupLoadedSOs()
        {
            IsInitialized = true;

            foreach (var entry in mySources)
                entry.Setup();
        }

        public void Release()
        {
            #if UNITY_EDITOR
            foreach (var entry in mySources)
                entry.DeInitialize();
            #endif

            mySources.Clear();

            if (_loadHandle.IsValid())
                _loadHandle.Release();

            loadCoroutine = null;
            _loadHandle = default;
            IsInitialized = false;
        }

        public KeyZBoundCollectionHandler(KeyZBoundCollectionSO<T> source) => _source = source;

        #if UNITY_EDITOR

        private readonly Type _targetType = typeof(KeyZBoundSO<T>);

        public void EditorTimeLoad()
        {
            foreach (var assetPath in KeyZEditorHooks.GetAddressableAssetPaths(_targetType, AddressablesLabel))
            {
                var so = AssetDatabase.LoadAssetAtPath<KeyZBoundSO<T>>(assetPath);
                if (so.Data == null) continue;

                try
                {
                    mySources.Add(so);
                }
                catch (Exception exception)
                {
                    Debug.LogError($"Failed to track SO: {so.name}", so);
                    Debug.LogException(exception);
                }
            }
        }

        #endif
    }
}