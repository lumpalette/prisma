using Godot;
using System.Collections.Generic;
using System.Diagnostics;
using GodotKey = Godot.Key;

namespace Prisma.Core.Input;

// Converts values from Input.Key to Godot.Key and viceversa.
internal static class KeyGodotConverter
{
    private static readonly GodotKey[] s_keyToGodot = GenerateKeyToGodotTable();
    private static readonly Dictionary<GodotKey, Key> s_godotToKey = GenerateGodotToKeyTable();

    public static GodotKey KeyToGodot(Key key)
    {
        return s_keyToGodot[(int)key];
    }

    public static Key GodotToKey(GodotKey key, KeyLocation location)
    {
        if (!s_godotToKey.TryGetValue(key, out var result))
        {
            return Key.None;
        }

        // Assume that if a location is specified, then the key must have left/right versions.
        if (location == KeyLocation.Right)
        {
            result++;
        }

        return result;
    }

    private static GodotKey[] GenerateKeyToGodotTable()
    {
        // if you thought Key was bad then look at this shi 🥀🥀🥀
        return [
            GodotKey.None,

            // Group 1: Text
            GodotKey.Space,
            GodotKey.Quoteleft,
            GodotKey.Minus,
            GodotKey.Equal,
            GodotKey.Bracketleft,
            GodotKey.Bracketright,
            GodotKey.Backslash,
            GodotKey.Semicolon,
            GodotKey.Apostrophe,
            GodotKey.Comma,
            GodotKey.Period,
            GodotKey.Slash,
            GodotKey.A,
            GodotKey.B,
            GodotKey.C,
            GodotKey.D,
            GodotKey.E,
            GodotKey.F,
            GodotKey.G,
            GodotKey.H,
            GodotKey.I,
            GodotKey.J,
            GodotKey.K,
            GodotKey.L,
            GodotKey.M,
            GodotKey.N,
            GodotKey.O,
            GodotKey.P,
            GodotKey.Q,
            GodotKey.R,
            GodotKey.S,
            GodotKey.T,
            GodotKey.U,
            GodotKey.V,
            GodotKey.W,
            GodotKey.X,
            GodotKey.Y,
            GodotKey.Z,
            GodotKey.Key0,
            GodotKey.Key1,
            GodotKey.Key2,
            GodotKey.Key3,
            GodotKey.Key4,
            GodotKey.Key5,
            GodotKey.Key6,
            GodotKey.Key7,
            GodotKey.Key8,
            GodotKey.Key9,

            // Group 2: Editing and navigation
            GodotKey.Enter,
            GodotKey.Tab,
            GodotKey.Backspace,
            GodotKey.Escape,
            GodotKey.Insert,
            GodotKey.Delete,
            GodotKey.Home,
            GodotKey.End,
            GodotKey.Pageup,
            GodotKey.Pagedown,
            GodotKey.Up,
            GodotKey.Down,
            GodotKey.Left,
            GodotKey.Right,     

            // Group 3: Modifiers
            GodotKey.Shift,
            GodotKey.Shift,
            GodotKey.Ctrl,
            GodotKey.Ctrl,
            GodotKey.Meta,
            GodotKey.Meta,
            GodotKey.Alt,
            GodotKey.Alt,          

            // Group 4: Lock and system
            GodotKey.Capslock,
            GodotKey.Numlock,
            GodotKey.Scrolllock,
            GodotKey.Print,
            GodotKey.Pause,
            GodotKey.Menu,         

            // Group 5: Numeric keypad
            GodotKey.Kp0,
            GodotKey.Kp1,
            GodotKey.Kp2,
            GodotKey.Kp3,
            GodotKey.Kp4,
            GodotKey.Kp5,
            GodotKey.Kp6,
            GodotKey.Kp7,
            GodotKey.Kp8,
            GodotKey.Kp9,
            GodotKey.KpAdd,
            GodotKey.KpSubtract,
            GodotKey.KpMultiply,
            GodotKey.KpDivide,
            GodotKey.KpPeriod,
            GodotKey.KpEnter,      

            // Group 6: Function
            GodotKey.F1,
            GodotKey.F2,
            GodotKey.F3,
            GodotKey.F4,
            GodotKey.F5,
            GodotKey.F6,
            GodotKey.F7,
            GodotKey.F8,
            GodotKey.F9,
            GodotKey.F10,
            GodotKey.F11,
            GodotKey.F12,
        ];
    }

    private static Dictionary<GodotKey, Key> GenerateGodotToKeyTable()
    {
        Debug.Assert(s_keyToGodot.Length == (int)Key.Count, $"{nameof(KeyGodotConverter)} is out of sync with {nameof(Key)}.");

        var fromGodot = new Dictionary<GodotKey, Key>();

        for (var i = Key.None; i < Key.Count; i++)
        {
            fromGodot.TryAdd(s_keyToGodot[(int)i], i);
        }

        return fromGodot;
    }
}
