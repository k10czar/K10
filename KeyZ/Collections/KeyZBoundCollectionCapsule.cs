#if UNITY_EDITOR
using System;

namespace Rogue.KeyZSystem
{
    public class KeyZBoundCollectionCapsule
    {
        public Func<bool> HasLoadedItems;
        public Func<KeyZ, bool> IsLoaded;
        public Func<KeyZ, IKeyZBoundSOData> Get;
    }
}
#endif