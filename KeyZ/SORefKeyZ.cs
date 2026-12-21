using System;
using Skyx.Trees;
using UnityEngine;

namespace Rogue.KeyZSystem
{
    [Serializable]
    [ClassTree("SO Ref")]
    public class SORefKeyZ : KeyZ
    {
        public override string DisplayName => displayName;
        public override int Value => hash;

        [SerializeField] private string displayName = HashKeyZ.InvalidHashName;
        [SerializeField] private int hash;

        #if UNITY_EDITOR
        #pragma warning disable CS0414
        [SerializeField] public string refPath;
        #pragma warning restore CS0414

        public SORefKeyZ(KeyZBoundSOBase target)
        {
            if (!target.Setup())
            {
                Debug.LogError("Trying to ref an SO that could not be setup!", target);
                return;
            }

            var key = target.Key;

            refPath = UnityEditor.AssetDatabase.GetAssetPath(target);
            hash = key.Value;
            displayName = key.DisplayName;
        }

        #endif

        public SORefKeyZ() {}

        public override void Copy(KeyZ target)
        {
            hash = target.Value;
            displayName = target.DisplayNameOrValue;
        }

        public override void SetHash(int newHash) => hash = newHash;

        protected override string DebugPrefix => "SORefKz";
    }
}