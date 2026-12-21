using System;
using UnityEngine;

namespace Rogue.KeyZSystem
{
    [Serializable]
    public class DummyKeyZ : KeyZ
    {
        public override string DisplayName => displayName;
        public override int Value => 0;

        [SerializeField] private string displayName;

        public override void Copy(KeyZ target) => displayName = target.DisplayName;
        public override void SetHash(int newHash) => Debug.Log($"Can't set hash on DummyKeyz!");

        public DummyKeyZ() {}
        public DummyKeyZ(string displayName) => this.displayName = displayName;

        protected override string DebugPrefix => "DummyKz";

        public static implicit operator DummyKeyZ(string fieldName) => new(fieldName);
    }
}