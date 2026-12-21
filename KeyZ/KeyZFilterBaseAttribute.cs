using System;
using System.Collections.Generic;
using UnityEngine;

namespace Rogue.KeyZSystem
{
    public abstract class KeyZFilterBaseAttribute : PropertyAttribute
    {
        #if UNITY_EDITOR
        public abstract HashSet<Type> GetValidTypes();
        #endif
    }
}
