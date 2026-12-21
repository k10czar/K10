using System;
using Rogue.Helpers;
using UnityEngine;

namespace Rogue.KeyZSystem
{
    [Serializable]
    public abstract class EnumKeyZ<T> : KeyZ where T : Enum
    {
        public override string DisplayName => value.Pretty();

        public override int Value => Convert.ToInt32(value);

        [SerializeField] private T value;

        protected EnumKeyZ() {}
        protected EnumKeyZ(T value) => this.value = value;

        public override void Copy(KeyZ target) => value = (T)(object)target.Value;
        public override void SetHash(int newHash) => value = (T)(object)newHash;

        protected override string DebugPrefix => "EnumKz";
    }

    public static class EnumKeyExtensions
    {
        public static DummyKeyZ ToDummyKey<T>(this T value) where T : Enum => new(value.ToString());
    }
}