using System;
using System.Collections.Generic;

namespace Rogue.KeyZSystem
{
    public class KeyProxy
    {
        private readonly HashSet<object> _keys = new();

        public void AddKey(object key) => _keys.Add(key);
        public void RemoveKey(object key) => _keys.Remove(key);

        public override bool Equals(object other)
        {
            foreach (var candidate in _keys)
            {
                if (candidate.Equals(other))
                    return true;
            }

            return false;
        }

        public override int GetHashCode() => throw new NotSupportedException("Don't use this!");
    }
}