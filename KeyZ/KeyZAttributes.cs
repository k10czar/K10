using System;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Rogue.KeyZSystem
{
    public class ValidRefKeyZAttribute : PropertyAttribute
    {
        public readonly Type ValidType;

        public ValidRefKeyZAttribute(Type validType)
        {
            Debug.Assert(validType.InheritsOrImplements(typeof(Object)));
            ValidType = validType;
        }
    }
}