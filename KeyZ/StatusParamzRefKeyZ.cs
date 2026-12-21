using System;
using Skyx.Trees;
using UnityEngine;

namespace Rogue.KeyZSystem
{
    [Serializable]
    [ClassTree("Status ParamZ Ref")]
    public class StatusParamzRefKeyZ : KeyZ
    {
        public override string DisplayName => displayName;
        public override int Value => hash;

        [SerializeField] private string displayName = HashKeyZ.InvalidHashName;
        [SerializeField] private int hash;

        public override void Copy(KeyZ target)
        {
            hash = target.Value;
            displayName = target.DisplayNameOrValue;
        }

        public override void SetHash(int newHash) => hash = newHash;

        protected override string DebugPrefix => "StatusPRefKz";
    }
}