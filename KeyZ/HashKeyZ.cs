// ReSharper disable NonReadonlyMemberInGetHashCode
using System;
using Skyx.Trees;
using UnityEngine;

namespace Rogue.KeyZSystem
{
    [Serializable]
    [ClassTree("Random Hash")]
    public class HashKeyZ : KeyZ
    {
        public const string StartingName = "New Hashed Entry";
        public const string InvalidHashName = "INVALID!";

        public override string DisplayName => displayName;
        public override int Value => hash;

        [SerializeField] private string displayName;
        [SerializeField] private int hash;

        public HashKeyZ()
        {
            displayName = StartingName;
            ResetHash();
        }

        public HashKeyZ(string defaultName)
        {
            displayName = defaultName;
            ResetHash();
        }

        public HashKeyZ(bool startInvalid)
        {
            displayName = InvalidHashName;
            hash = 0;
        }

        public HashKeyZ(int defaultHash, string displayName = StartingName)
        {
            this.displayName = displayName;
            hash = defaultHash;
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
                hash = GenerateHash();
                if (hash > 0) hash *= -1;
            } while (hash >= 0);
        }

        public static int GenerateHash() => BitConverter.ToInt32(Guid.NewGuid().ToByteArray(), 0);

        protected override string DebugPrefix => "HashKz";
    }
}