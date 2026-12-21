using System;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace Rogue.KeyZSystem
{
    [NoAutoStaticsCleanup]
    public abstract class KeyZBoundCollectionSO<T> : ScriptableObject
        where T : IKeyZBound
    {
        [field: SerializeField] public AssetLabelReference AddressablesLabel { get; private set; }

        public abstract Coroutine Load(bool force = false);
        public abstract void Release();

        #if UNITY_EDITOR

        [field: SerializeField] public string AddressablesGroupName { get; private set; }

        public bool HasLabel(string label) => AddressablesLabel.labelString == label;

        // The persistence of this is handled by KeyZBoundCollection
        [NonSerialized] public KeyZBoundCollectionHandler<T> EditorOnlyHandler;

        #endif
    }
}