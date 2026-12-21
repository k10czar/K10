// ReSharper disable NonReadonlyMemberInGetHashCode
using System;
using UnityEngine;

namespace Rogue.KeyZSystem
{
    [Serializable]
    public class SOHashKeyZ : KeyZ
    {
        public const string StartingName = "SO Hash Key";

        public override string DisplayName => displayName;
        public override int Value => hash;

        [SerializeField] private string displayName;
        [SerializeField] private int hash;

        public SOHashKeyZ()
        {
            displayName = StartingName;
            ResetHash();
        }

        public override void SetHash(int newHash) => hash = newHash;

        public override void Copy(KeyZ target)
        {
            hash = target.Value;
            displayName = target.DisplayNameOrValue;
        }

        public void ResetHash()
        {
            do
            {
                hash = HashKeyZ.GenerateHash();
                if (hash > 0) hash *= -1;
            } while (hash >= 0);
        }

        protected override string DebugPrefix => "SOKz";
    }
}