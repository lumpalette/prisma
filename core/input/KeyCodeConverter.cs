using Godot;
using System;

namespace Prisma.Core.Input;

// Converts KeyCode to Key values and viceversa.
internal static class KeyCodeConverter
{
    public static KeyCode ToCode(Key key, KeyLocation location)
    {
        var code = key switch
        {
            Key.None => KeyCode.None,

            // --- Control & Editing ---
            Key.Space => KeyCode.Space,
            Key.Enter => KeyCode.Enter,
            Key.Tab => KeyCode.Tab,
            Key.Backspace => KeyCode.Backspace,
            Key.Escape => KeyCode.Escape,
            Key.Insert => KeyCode.Insert,
            Key.Delete => KeyCode.Delete,

            // --- Navigation ---
            Key.Home => KeyCode.Home,
            Key.End => KeyCode.End,
            Key.Pageup => KeyCode.PageUp,
            Key.Pagedown => KeyCode.PageDown,
            Key.Up => KeyCode.Up,
            Key.Down => KeyCode.Down,
            Key.Left => KeyCode.Left,
            Key.Right => KeyCode.Right,

            // --- Letters ---
            Key.A => KeyCode.A,
            Key.B => KeyCode.B,
            Key.C => KeyCode.C,
            Key.D => KeyCode.D,
            Key.E => KeyCode.E,
            Key.F => KeyCode.F,
            Key.G => KeyCode.G,
            Key.H => KeyCode.H,
            Key.I => KeyCode.I,
            Key.J => KeyCode.J,
            Key.K => KeyCode.K,
            Key.L => KeyCode.L,
            Key.M => KeyCode.M,
            Key.N => KeyCode.N,
            Key.O => KeyCode.O,
            Key.P => KeyCode.P,
            Key.Q => KeyCode.Q,
            Key.R => KeyCode.R,
            Key.S => KeyCode.S,
            Key.T => KeyCode.T,
            Key.U => KeyCode.U,
            Key.V => KeyCode.V,
            Key.W => KeyCode.W,
            Key.X => KeyCode.X,
            Key.Y => KeyCode.Y,
            Key.Z => KeyCode.Z,

            // --- Digits ---
            Key.Key0 => KeyCode.Digit0,
            Key.Key1 => KeyCode.Digit1,
            Key.Key2 => KeyCode.Digit2,
            Key.Key3 => KeyCode.Digit3,
            Key.Key4 => KeyCode.Digit4,
            Key.Key5 => KeyCode.Digit5,
            Key.Key6 => KeyCode.Digit6,
            Key.Key7 => KeyCode.Digit7,
            Key.Key8 => KeyCode.Digit8,
            Key.Key9 => KeyCode.Digit9,

            // --- Punctuation & Symbols ---
            Key.Quoteleft => KeyCode.Backquote,
            Key.Minus => KeyCode.Minus,
            Key.Equal => KeyCode.Equals,
            Key.Bracketleft => KeyCode.LeftBracket,
            Key.Bracketright => KeyCode.RightBracket,
            Key.Backslash => KeyCode.Backslash,
            Key.Semicolon => KeyCode.Semicolon,
            Key.Apostrophe => KeyCode.Quote,
            Key.Comma => KeyCode.Comma,
            Key.Period => KeyCode.Period,
            Key.Slash => KeyCode.Slash,

            // --- Modifiers ---
            Key.Shift => KeyCode.LeftShift,
            Key.Ctrl => KeyCode.LeftCtrl,
            Key.Alt => KeyCode.LeftAlt,
            Key.Meta => KeyCode.LeftMeta,

            // --- Locks & System ---
            Key.Capslock => KeyCode.CapsLock,
            Key.Numlock => KeyCode.NumLock,
            Key.Scrolllock => KeyCode.ScrollLock,
            Key.Print => KeyCode.PrintScreen,
            Key.Pause => KeyCode.Pause,
            Key.Menu => KeyCode.Menu,

            // --- Numpad ---
            Key.Kp0 => KeyCode.Numpad0,
            Key.Kp1 => KeyCode.Numpad1,
            Key.Kp2 => KeyCode.Numpad2,
            Key.Kp3 => KeyCode.Numpad3,
            Key.Kp4 => KeyCode.Numpad4,
            Key.Kp5 => KeyCode.Numpad5,
            Key.Kp6 => KeyCode.Numpad6,
            Key.Kp7 => KeyCode.Numpad7,
            Key.Kp8 => KeyCode.Numpad8,
            Key.Kp9 => KeyCode.Numpad9,
            Key.KpAdd => KeyCode.NumpadAdd,
            Key.KpSubtract => KeyCode.NumpadSubtract,
            Key.KpMultiply => KeyCode.NumpadMultiply,
            Key.KpDivide => KeyCode.NumpadDivide,
            Key.KpPeriod => KeyCode.NumpadPeriod,
            Key.KpEnter => KeyCode.NumpadEnter,

            // --- Function Keys ---
            Key.F1 => KeyCode.F1,
            Key.F2 => KeyCode.F2,
            Key.F3 => KeyCode.F3,
            Key.F4 => KeyCode.F4,
            Key.F5 => KeyCode.F5,
            Key.F6 => KeyCode.F6,
            Key.F7 => KeyCode.F7,
            Key.F8 => KeyCode.F8,
            Key.F9 => KeyCode.F9,
            Key.F10 => KeyCode.F10,
            Key.F11 => KeyCode.F11,
            Key.F12 => KeyCode.F12,

            _ => KeyCode.None
        };

        // Only modifiers have a right version; an unspecified location defaults to the left one.
        if (location != KeyLocation.Right)
        {
            return code;
        }

        return code switch
        {
            KeyCode.LeftShift => KeyCode.RightShift,
            KeyCode.LeftCtrl => KeyCode.RightCtrl,
            KeyCode.LeftAlt => KeyCode.RightAlt,
            KeyCode.LeftMeta => KeyCode.RightMeta,
            _ => code
        };
    }

    public static (Key Key, KeyLocation Location) ToKey(KeyCode code)
    {
        var key = code switch
        {
            KeyCode.None => Key.None,

            // --- Control & Editing ---
            KeyCode.Space => Key.Space,
            KeyCode.Enter => Key.Enter,
            KeyCode.Tab => Key.Tab,
            KeyCode.Backspace => Key.Backspace,
            KeyCode.Escape => Key.Escape,
            KeyCode.Insert => Key.Insert,
            KeyCode.Delete => Key.Delete,

            // --- Navigation ---
            KeyCode.Home => Key.Home,
            KeyCode.End => Key.End,
            KeyCode.PageUp => Key.Pageup,
            KeyCode.PageDown => Key.Pagedown,
            KeyCode.Up => Key.Up,
            KeyCode.Down => Key.Down,
            KeyCode.Left => Key.Left,
            KeyCode.Right => Key.Right,

            // --- Letters ---
            KeyCode.A => Key.A,
            KeyCode.B => Key.B,
            KeyCode.C => Key.C,
            KeyCode.D => Key.D,
            KeyCode.E => Key.E,
            KeyCode.F => Key.F,
            KeyCode.G => Key.G,
            KeyCode.H => Key.H,
            KeyCode.I => Key.I,
            KeyCode.J => Key.J,
            KeyCode.K => Key.K,
            KeyCode.L => Key.L,
            KeyCode.M => Key.M,
            KeyCode.N => Key.N,
            KeyCode.O => Key.O,
            KeyCode.P => Key.P,
            KeyCode.Q => Key.Q,
            KeyCode.R => Key.R,
            KeyCode.S => Key.S,
            KeyCode.T => Key.T,
            KeyCode.U => Key.U,
            KeyCode.V => Key.V,
            KeyCode.W => Key.W,
            KeyCode.X => Key.X,
            KeyCode.Y => Key.Y,
            KeyCode.Z => Key.Z,

            // --- Digits ---
            KeyCode.Digit0 => Key.Key0,
            KeyCode.Digit1 => Key.Key1,
            KeyCode.Digit2 => Key.Key2,
            KeyCode.Digit3 => Key.Key3,
            KeyCode.Digit4 => Key.Key4,
            KeyCode.Digit5 => Key.Key5,
            KeyCode.Digit6 => Key.Key6,
            KeyCode.Digit7 => Key.Key7,
            KeyCode.Digit8 => Key.Key8,
            KeyCode.Digit9 => Key.Key9,

            // --- Punctuation & Symbols ---
            KeyCode.Backquote => Key.Quoteleft,
            KeyCode.Minus => Key.Minus,
            KeyCode.Equals => Key.Equal,
            KeyCode.LeftBracket => Key.Bracketleft,
            KeyCode.RightBracket => Key.Bracketright,
            KeyCode.Backslash => Key.Backslash,
            KeyCode.Semicolon => Key.Semicolon,
            KeyCode.Quote => Key.Apostrophe,
            KeyCode.Comma => Key.Comma,
            KeyCode.Period => Key.Period,
            KeyCode.Slash => Key.Slash,

            // --- Modifiers ---
            KeyCode.LeftShift => Key.Shift,
            KeyCode.RightShift => Key.Shift,
            KeyCode.LeftCtrl => Key.Ctrl,
            KeyCode.RightCtrl => Key.Ctrl,
            KeyCode.LeftAlt => Key.Alt,
            KeyCode.RightAlt => Key.Alt,
            KeyCode.LeftMeta => Key.Meta,
            KeyCode.RightMeta => Key.Meta,

            // --- Locks & System ---
            KeyCode.CapsLock => Key.Capslock,
            KeyCode.NumLock => Key.Numlock,
            KeyCode.ScrollLock => Key.Scrolllock,
            KeyCode.PrintScreen => Key.Print,
            KeyCode.Pause => Key.Pause,
            KeyCode.Menu => Key.Menu,

            // --- Numpad ---
            KeyCode.Numpad0 => Key.Kp0,
            KeyCode.Numpad1 => Key.Kp1,
            KeyCode.Numpad2 => Key.Kp2,
            KeyCode.Numpad3 => Key.Kp3,
            KeyCode.Numpad4 => Key.Kp4,
            KeyCode.Numpad5 => Key.Kp5,
            KeyCode.Numpad6 => Key.Kp6,
            KeyCode.Numpad7 => Key.Kp7,
            KeyCode.Numpad8 => Key.Kp8,
            KeyCode.Numpad9 => Key.Kp9,
            KeyCode.NumpadAdd => Key.KpAdd,
            KeyCode.NumpadSubtract => Key.KpSubtract,
            KeyCode.NumpadMultiply => Key.KpMultiply,
            KeyCode.NumpadDivide => Key.KpDivide,
            KeyCode.NumpadPeriod => Key.KpPeriod,
            KeyCode.NumpadEnter => Key.KpEnter,

            // --- Function Keys ---
            KeyCode.F1 => Key.F1,
            KeyCode.F2 => Key.F2,
            KeyCode.F3 => Key.F3,
            KeyCode.F4 => Key.F4,
            KeyCode.F5 => Key.F5,
            KeyCode.F6 => Key.F6,
            KeyCode.F7 => Key.F7,
            KeyCode.F8 => Key.F8,
            KeyCode.F9 => Key.F9,
            KeyCode.F10 => Key.F10,
            KeyCode.F11 => Key.F11,
            KeyCode.F12 => Key.F12,

            _ => throw new ArgumentOutOfRangeException(nameof(code), code, "Invalid KeyCode value received.")
        };

        var location = code switch
        {
            KeyCode.LeftShift
            or KeyCode.LeftCtrl
            or KeyCode.LeftAlt
            or KeyCode.LeftMeta => KeyLocation.Left,

            KeyCode.RightShift
            or KeyCode.RightCtrl
            or KeyCode.RightAlt
            or KeyCode.RightMeta => KeyLocation.Right,

            _ => KeyLocation.Unspecified
        };

        return (key, location);
    }
}
