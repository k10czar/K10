// ReSharper disable NonReadonlyMemberInGetHashCode
using System;
using Skyx.Trees;
using UnityEngine;

namespace Rogue.KeyZSystem
{
    [Serializable]
    [ClassTree("Target Hash")]
    public class TargetHashKeyZ : KeyZ
    {
        public override string DisplayName => displayName;
        public override int Value => hash;

        [SerializeField] private string displayName;
        [SerializeField] private int hash;

        public TargetHashKeyZ()
        {
            displayName = HashKeyZ.InvalidHashName;
            hash = 0;
        }

        public override void SetHash(int newHash) => hash = newHash;

        public override void Copy(KeyZ target)
        {
            hash = target.Value;
            displayName = target.DisplayNameOrValue;
        }

        protected override string DebugPrefix => "TargetKz";
    }
}