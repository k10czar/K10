using Object = UnityEngine.Object;

namespace Rogue.KeyZSystem
{
    public interface IKeyBound<out T>
    {
        public T Key { get; }
    }

    public interface IKeyZBound : IKeyBound<KeyZ> {}

    public interface IKeyZBoundObj : IKeyZBound
    {
        public Object SourceObj { get; }
    }

    public interface IKeyZBoundSOData : IKeyZBoundObj
    {
        public KeyZBoundSOBase SourceSO { get; set; }
    }
}