using UnityEngine;

namespace Rogue.KeyZSystem
{
    public abstract class KeyZBoundSOBase : ScriptableObject, IKeyZBoundObj
    {
        public abstract KeyZ Key { get; }
        public Object SourceObj => this;

        public virtual bool Setup(bool force = false) => false;

        #if UNITY_EDITOR
        public abstract void DeInitialize();
        public abstract void FixNewSOKey();
        #endif
    }

    public abstract class KeyZBoundSO<T> : KeyZBoundSOBase
        where T : IKeyZBound
    {
        public override KeyZ Key => Data.Key;
        public abstract T Data { get; }
    }
}