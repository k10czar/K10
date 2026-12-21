using System;

namespace Rogue.KeyZSystem
{
    [Serializable]
    public abstract class KeyZ : IEquatable<KeyZ>, IEquatable<Enum>
    {
        public abstract string DisplayName { get; }
        public abstract int Value { get; }

        public string StringValue => Value.ToString();
        public string DisplayNameOrValue => string.IsNullOrEmpty(DisplayName) ? StringValue : DisplayName;

        public abstract void Copy(KeyZ target);
        public abstract void SetHash(int newHash);

        public bool Is<T>(T target) where T: Enum => Convert.ToInt32(target) == Value;

        public override bool Equals(object obj) => obj is KeyZ otherKeyz && Equals(otherKeyz);
        public bool Equals(KeyZ other) => Value == other?.Value;
        public bool Equals(Enum other) => Value == Convert.ToInt32(other);

        public override int GetHashCode() => Value;

        protected abstract string DebugPrefix { get; }

        public override string ToString() => $"{DebugPrefix}({DisplayName.ToStringOrNull()}|{Value})";
    }
}