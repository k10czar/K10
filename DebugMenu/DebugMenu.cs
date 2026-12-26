using System;
using System.Collections.Generic;
using UnityEngine;

namespace K10
{
    /// <summary>
    /// One debug menu for the whole game. Each system adds a section with what it offers when it starts, and disposes of it when it ends,
    /// so the menu always shows what the current scene has:
    /// <code>section = DebugMenu.Add( "🚗  CAR" ).Button( "Back to the start", ResetCar, KeyCode.R ).Toggle( "Ghost", () => ghost, on => ghost = on );</code>
    /// F1 opens it. Mouse, or arrows and Enter. The keys of the entries also work while it is closed.
    /// It exists in the editor, in development builds and where DEBUG_MENU is defined. Elsewhere Add still works and nothing shows.
    /// It reads keys from IMGUI events, so it works with either input system. For a pad, call Toggle, Move and Run.
    /// </summary>
    public sealed class DebugMenu : MonoBehaviour
    {
#if UNITY_EDITOR || DEVELOPMENT_BUILD || DEBUG_MENU
        public const bool AVAILABLE = true;
#else
        public const bool AVAILABLE = false;
#endif
        static readonly List<DebugMenuSection> sections = new();
        static DebugMenu current;
        static bool open;

        readonly HashSet<KeyCode> held = new();
        readonly List<Action> pending = new();
        readonly List<(Rect at, Action run)> slots = new();
        int selected = -1, drawing;
        float height;

        public static string Title { get; set; } = "🛠️  DEBUG MENU";
        public static KeyCode OpenKey { get; set; } = KeyCode.F1;
        /// <summary>Draws at the right of the screen instead of the left, where other panels may be.</summary>
        public static bool Right { get; set; }
        /// <summary>The game decides what opening means: free the mouse, hold the player, stop time.</summary>
        public static event Action<bool> Toggled;

        public static bool IsOpen
        {
            get => open;
            set
            {
                if( open == value || value && !current ) return;
                open = value;
                if( current ) current.selected = -1;
                Toggled?.Invoke( value );
            }
        }

        [RuntimeInitializeOnLoadMethod( RuntimeInitializeLoadType.SubsystemRegistration )]
        static void Forget()
        {
            sections.Clear();
            current = null;
            open = false;
            Toggled = null;
        }

        /// <summary>A new section. Lower orders come first. Dispose of it when what it controls is gone.</summary>
        public static DebugMenuSection Add( string title, int order = 0 )
        {
            var section = new DebugMenuSection( title, order );
            var at = sections.FindIndex( s => s.order > order );
            sections.Insert( at < 0 ? sections.Count : at, section );
            if( AVAILABLE && !current && Application.isPlaying )
            {
                current = new GameObject( "Debug menu" ).AddComponent<DebugMenu>();
                current.useGUILayout = false;
                DontDestroyOnLoad( current.gameObject );
            }
            return section;
        }

        internal static void Remove( DebugMenuSection section )
        {
            sections.Remove( section );
            if( sections.Count == 0 ) IsOpen = false;
        }

        public static void Toggle() => IsOpen = !IsOpen;

        /// <summary>Moves the selection to the nearest entry that way: x to the right, y down.</summary>
        public static void Move( int x, int y )
        {
            if( !open || !current || current.slots.Count == 0 ) return;
            var slots = current.slots;
            if( current.selected < 0 || current.selected >= slots.Count ) { current.selected = 0; return; }
            var from = slots[current.selected].at.center;
            var best = float.MaxValue;
            var found = current.selected;
            for( int i = 0; i < slots.Count; i++ )
            {
                var way = slots[i].at.center - from;
                var along = way.x * x + way.y * y;
                if( along < 2 ) continue;
                var aside = Mathf.Abs( x != 0 ? way.y : way.x );
                if( x != 0 && aside > 2 ) continue;
                var score = along * 4 + aside;
                if( score >= best ) continue;
                best = score;
                found = i;
            }
            current.selected = found;
        }

        /// <summary>Does what the selected entry does.</summary>
        public static void Run()
        {
            if( open && current && current.selected >= 0 && current.selected < current.slots.Count ) current.pending.Add( current.slots[current.selected].run );
        }

        // nothing runs inside OnGUI, where an action could take away what is being drawn
        void Update()
        {
            if( pending.Count == 0 ) return;
            var now = pending.ToArray();
            pending.Clear();
            foreach( var action in now ) action();
        }

        void OnApplicationFocus( bool focus ) => held.Clear();

        void OnDestroy()
        {
            if( current != this ) return;
            IsOpen = false;
            current = null;
        }

        void OnGUI()
        {
            var e = Event.current;
            if( e.type == EventType.KeyUp ) held.Remove( e.keyCode );
            // a key that is held down repeats its event
            if( e.type == EventType.KeyDown && e.keyCode != KeyCode.None && held.Add( e.keyCode ) && Press( e.keyCode ) ) e.Use();
            if( !open || e.type is EventType.KeyDown or EventType.KeyUp or EventType.Layout or EventType.Used ) return;

            if( DebugMenuGUI.Begin( Title, OpenKey.ToString(), height, Right ) ) pending.Add( () => IsOpen = false );
            slots.Clear();
            drawing = 0;
            foreach( var section in sections )
            {
                DebugMenuGUI.Section( section.title );
                foreach( var draw in section.entries ) draw( this );
            }
            height = DebugMenuGUI.End();
        }

        bool Press( KeyCode key )
        {
            if( key == OpenKey ) { pending.Add( Toggle ); return true; }
            if( open )
            {
                switch( key )
                {
                    case KeyCode.Escape: pending.Add( () => IsOpen = false ); return true;
                    case KeyCode.UpArrow: Move( 0, -1 ); return true;
                    case KeyCode.DownArrow: Move( 0, 1 ); return true;
                    case KeyCode.LeftArrow: Move( -1, 0 ); return true;
                    case KeyCode.RightArrow: Move( 1, 0 ); return true;
                    case KeyCode.Return or KeyCode.KeypadEnter: Run(); return true;
                }
            }
            foreach( var section in sections )
                if( section.keys.TryGetValue( key, out var action ) ) { pending.Add( action ); return true; }
            return false;
        }

        internal bool Selected => drawing == selected;

        internal void Slot( bool clicked, Action run )
        {
            slots.Add( ( DebugMenuGUI.Last, run ) );
            drawing++;
            if( clicked ) pending.Add( run );
        }
    }

    /// <summary>A group of entries that one system adds to the debug menu.</summary>
    public sealed class DebugMenuSection : IDisposable
    {
        internal readonly string title;
        internal readonly int order;
        internal readonly List<Action<DebugMenu>> entries = new();
        internal readonly Dictionary<KeyCode, Action> keys = new();

        internal DebugMenuSection( string title, int order )
        {
            this.title = title;
            this.order = order;
        }

        public void Dispose() => DebugMenu.Remove( this );

        /// <param name="closes">Closes the menu too, for actions that go back to playing.</param>
        public DebugMenuSection Button( string text, Action action, KeyCode key = KeyCode.None, bool closes = false )
        {
            if( action == null ) throw new ArgumentNullException( nameof( action ) );
            Bind( key, action );
            var run = closes ? () => { action(); DebugMenu.IsOpen = false; } : action;
            var cap = Cap( key );
            entries.Add( menu => menu.Slot( DebugMenuGUI.Button( text, cap, menu.Selected ), run ) );
            return this;
        }

        /// <param name="hint">The name of a key that the game itself reads for this.</param>
        public DebugMenuSection Toggle( string text, Func<bool> get, Action<bool> set, KeyCode key = KeyCode.None, string hint = null )
        {
            if( get == null || set == null ) throw new ArgumentNullException( get == null ? nameof( get ) : nameof( set ) );
            Action flip = () => set( !get() );
            Bind( key, flip );
            var cap = Cap( key ) ?? hint;
            entries.Add( menu => menu.Slot( DebugMenuGUI.Toggle( text, get(), cap, menu.Selected ), flip ) );
            return this;
        }

        /// <summary>Buttons side by side. With current, the one in use is marked.</summary>
        public DebugMenuSection Grid( IReadOnlyList<string> names, Action<int> pick, int columns = 3, Func<int> current = null, bool closes = false )
        {
            if( names == null || pick == null ) throw new ArgumentNullException( names == null ? nameof( names ) : nameof( pick ) );
            var runs = new Action[names.Count];
            for( int i = 0; i < runs.Length; i++ )
            {
                var index = i;
                runs[i] = () => { pick( index ); if( closes ) DebugMenu.IsOpen = false; };
            }
            entries.Add( menu =>
            {
                var now = current?.Invoke() ?? -1;
                for( int i = 0; i < runs.Length; i++ ) menu.Slot( DebugMenuGUI.Cell( names[i], i, runs.Length, columns, i == now, menu.Selected ), runs[i] );
            } );
            return this;
        }

        /// <summary>A line that is read again each time it is drawn.</summary>
        public DebugMenuSection Info( Func<string> text )
        {
            if( text == null ) throw new ArgumentNullException( nameof( text ) );
            entries.Add( _ => DebugMenuGUI.Label( text() ) );
            return this;
        }

        void Bind( KeyCode key, Action action )
        {
            if( key != KeyCode.None ) keys[key] = action;
        }

        static string Cap( KeyCode key ) => key == KeyCode.None ? null : key.ToString();
    }
}
