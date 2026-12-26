using UnityEngine;

namespace K10
{
    /// <summary>
    /// The look of the debug menu, with IMGUI: a dark rounded panel with an accent stripe, sections, buttons with their key cap,
    /// ON/OFF pills and grids. Called from OnGUI between Begin and End, top to bottom, in a 1080p layout scaled with the screen.
    /// DebugMenu draws with it, and other debug panels can use it too.
    /// </summary>
    public static class DebugMenuGUI
    {
        static readonly Color BACKGROUND = new( .075f, .085f, .11f, .94f );
        static readonly Color ACCENT = new( 1f, .62f, .2f );
        static readonly Color TITLE = new( 1f, .93f, .82f );
        static readonly Color TEXT = new( .9f, .92f, .95f );
        static readonly Color MUTED = new( .55f, .6f, .68f );
        static readonly Color GOOD = new( .35f, .85f, .5f );
        static readonly Color ROW = new( 1, 1, 1, .045f );
        static readonly Color HOVER = new( 1, 1, 1, .1f );
        static readonly Color LINE = new( 1, 1, 1, .08f );

        public const float WIDTH = 400;
        const float MARGIN = 20, PAD = 16, BUTTON = 32, SPACING = 4;

        static GUIStyle label;
        static GUIStyle hit;
        static float scale, x, y, w, top;
        static bool firstSection;

        /// <summary>Where the last button, switch or cell was drawn, in the 1080p layout.</summary>
        public static Rect Last { get; private set; }

        /// <summary>
        /// Starts a panel: its title and the key that closes it. height is the menu's own, kept between frames (what End returned).
        /// True when its close button was clicked.
        /// </summary>
        public static bool Begin( string title, string closeKey, float height, bool right = false, float width = WIDTH )
        {
            // a menu taller than the screen shrinks instead of losing its end
            scale = Mathf.Min( Mathf.Max( .75f, Screen.height / 1080f ), Screen.height / Mathf.Max( 1, height + MARGIN * 2 ) );
            label ??= new GUIStyle( GUI.skin.label ) { richText = false, wordWrap = false, clipping = TextClipping.Clip, padding = new RectOffset() };
            hit ??= new GUIStyle();
            firstSection = true;

            var panel = new Rect( right ? Screen.width / scale - width - MARGIN : MARGIN, MARGIN, width, Mathf.Max( height, 60 ) );
            Fill( panel, BACKGROUND, 10 );
            Fill( new Rect( panel.x, panel.y + 10, 3, panel.height - 20 ), ACCENT, 1.5f );
            x = panel.x + PAD;
            w = panel.width - PAD * 2;
            top = panel.y;
            y = panel.y + PAD;

            Text( new Rect( x, y, w, 24 ), title, TITLE, 15, FontStyle.Bold );
            var closeWidth = KeyWidth( closeKey ) + 44;
            var close = new Rect( x + w - closeWidth, y - 2, closeWidth, 24 );
            if( Over( close ) ) Fill( close, HOVER, 5 );
            Text( new Rect( Key( close.x + 4, y + 1, closeKey ), y + 3, 40, 18 ), "close", MUTED, 11, FontStyle.Normal );
            y += 26;
            Fill( new Rect( x, y, w, 1 ), LINE );
            y += 6;
            return Clicked( close );
        }

        /// <summary>Ends the panel: the height its content took, for the next Begin.</summary>
        public static float End() => y - top + PAD - SPACING;

        /// <summary>A section's title (an emoji first reads well), with a line under it.</summary>
        public static void Section( string title )
        {
            y += firstSection ? 4 : 12;
            firstSection = false;
            Text( new Rect( x, y + 4, w, 18 ), title, ACCENT, 11, FontStyle.Bold );
            Fill( new Rect( x, y + 23, w, 1 ), LINE );
            y += 30;
        }

        /// <summary>A full-width button, its key cap on the right when it has one.</summary>
        public static bool Button( string text, string key = null, bool selected = false ) => Button( Row(), text, key, false, false, selected );

        /// <summary>A switch: its name and an ON/OFF pill, its key cap beside the pill. True when it was clicked.</summary>
        public static bool Toggle( string text, bool on, string key = null, bool selected = false )
        {
            var at = Row();
            Back( at, false, selected );
            Text( new Rect( at.x + 12, at.y + 7, at.width - 100, 20 ), text, TEXT, 13, FontStyle.Normal );
            var pill = new Rect( at.xMax - 54, at.y + 7, 46, 18 );
            Fill( pill, on ? Fade( GOOD, .28f ) : LINE, 9 );
            Text( new Rect( pill.x, pill.y + 2, pill.width, 16 ), on ? "ON" : "OFF", on ? GOOD : MUTED, 10, FontStyle.Bold, TextAnchor.UpperCenter );
            if( !string.IsNullOrEmpty( key ) ) Key( pill.x - KeyWidth( key ) - 8, at.y + 7, key );
            return Clicked( at );
        }

        /// <summary>One cell of a grid. Call it for each index in order; the last one closes the grid.</summary>
        public static bool Cell( string text, int index, int count, int columns, bool current = false, bool selected = false )
        {
            var width = ( w - SPACING * ( columns - 1 ) ) / columns;
            var clicked = Button( Last = new Rect( x + index % columns * ( width + SPACING ), y, width, BUTTON ), text, null, true, current, selected );
            if( index % columns == columns - 1 || index == count - 1 ) y += BUTTON + SPACING;
            return clicked;
        }

        /// <summary>A line of information.</summary>
        public static void Label( string text )
        {
            Text( new Rect( x + 4, y + 2, w - 8, 18 ), text, MUTED, 12, FontStyle.Normal );
            y += 22;
        }

        static Rect Row()
        {
            Last = new Rect( x, y, w, BUTTON );
            y += BUTTON + SPACING;
            return Last;
        }

        static bool Button( Rect at, string text, string key, bool center, bool current, bool selected )
        {
            Back( at, current, selected );
            var inset = center ? 0 : 12;
            Text( new Rect( at.x + inset, at.y + 7, at.width - inset, 20 ), text, current ? TITLE : TEXT, 13, current ? FontStyle.Bold : FontStyle.Normal, center ? TextAnchor.UpperCenter : TextAnchor.UpperLeft );
            if( !string.IsNullOrEmpty( key ) ) Key( at.xMax - KeyWidth( key ) - 8, at.y + 7, key );
            return Clicked( at );
        }

        static void Back( Rect at, bool current, bool selected )
        {
            // the selection of the keyboard or pad is a frame, so it never looks like the current choice
            if( selected )
            {
                Fill( at, ACCENT, 6 );
                at = new Rect( at.x + 1.5f, at.y + 1.5f, at.width - 3, at.height - 3 );
                Fill( at, Fade( BACKGROUND, 1 ), 5 );
            }
            Fill( at, current ? Fade( ACCENT, .28f ) : Over( at ) ? HOVER : ROW, 5 );
        }

        static Color Fade( Color color, float alpha ) => new( color.r, color.g, color.b, alpha );

        static float KeyWidth( string key )
        {
            label.fontSize = FontSize( 10 );
            label.fontStyle = FontStyle.Bold;
            return Mathf.Max( 24, label.CalcSize( new GUIContent( key ) ).x / scale + 12 );
        }

        // a key cap: its name in a small raised box
        static float Key( float kx, float ky, string key )
        {
            var r = new Rect( kx, ky, KeyWidth( key ), 18 );
            Fill( r, LINE, 4 );
            Fill( new Rect( r.x, r.yMax - 2, r.width, 2 ), new Color( 1, 1, 1, .12f ), 1 );
            Text( new Rect( r.x, r.y + 2, r.width, 16 ), key, TEXT, 10, FontStyle.Bold, TextAnchor.UpperCenter );
            return r.xMax + 6;
        }

        static bool Over( Rect at ) => Scaled( at ).Contains( Event.current.mousePosition );
        static bool Clicked( Rect at ) => GUI.Button( Scaled( at ), GUIContent.none, hit );
        static Rect Scaled( Rect at ) => new( at.x * scale, at.y * scale, at.width * scale, at.height * scale );
        static int FontSize( int size ) => Mathf.Max( 1, Mathf.RoundToInt( size * scale ) );

        static void Text( Rect at, string text, Color color, int size, FontStyle style, TextAnchor anchor = TextAnchor.UpperLeft )
        {
            if( Event.current.type != EventType.Repaint ) return;
            label.fontSize = FontSize( size );
            label.fontStyle = style;
            label.alignment = anchor;
            label.normal.textColor = color;
            GUI.Label( Scaled( at ), text, label );
        }

        static void Fill( Rect at, Color color, float radius = 0 )
        {
            if( Event.current.type != EventType.Repaint ) return;
            GUI.DrawTexture( Scaled( at ), Texture2D.whiteTexture, ScaleMode.StretchToFill, true, 0, color, 0, radius * scale );
        }
    }
}
