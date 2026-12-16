namespace Prisma.Core.Input;

/// <summary>
/// Provides extension members for various types in the input system.
/// </summary>
public static class Extensions
{
    /// <summary>
    /// Provides instance extension members for <see cref="Key"/>.
    /// </summary>
    /// <param name="key">The key to extend.</param>
    extension(Key key)
    {
        /// <summary>
        /// Gets a value indicating whether the key represents an actual key on the keyboard.
        /// </summary>
        public bool IsValid => key is > Key.None and < Key.Count;

        /// <summary>
        /// Gets a value indicating whether the key is a printable character key (letters, digits, symbols, or space).
        /// </summary>
        public bool IsText => key is >= Key.Space and <= Key.Digit9;

        /// <summary>
        /// Gets a value indicating whether the key is an editing or navigation key.
        /// </summary>
        public bool IsEditingOrNavigation => key is >= Key.Enter and <= Key.Right;

        /// <summary>
        /// Gets a value indicating whether the key is a modifier key (shift, ctrl, meta, or alt).
        /// </summary>
        public bool IsModifier => key is >= Key.LeftShift and <= Key.RightAlt;

        /// <summary>
        /// Gets a value indicating whether the key is a lock or system key.
        /// </summary>
        public bool IsLockOrSystem => key is >= Key.CapsLock and <= Key.Menu;

        /// <summary>
        /// Gets a value indicating whether the key is on the numeric keypad.
        /// </summary>
        public bool IsNumpad => key is >= Key.Numpad0 and <= Key.NumpadEnter;

        /// <summary>
        /// Gets a value indicating whether the key is a function key (F1–F12).
        /// </summary>
        public bool IsFunction => key is >= Key.F1 and <= Key.F12;

        /// <summary>
        /// Gets a value indicating whether the key is a symbol or punctuation key in the main key block.
        /// </summary>
        public bool IsSymbol => key is >= Key.Backquote and <= Key.Slash;

        /// <summary>
        /// Gets a value indicating whether the key is a letter key (A–Z).
        /// </summary>
        public bool IsLetter => key is >= Key.A and <= Key.Z;

        /// <summary>
        /// Gets a value indicating whether the key is a digit key in the main number row (0–9).
        /// </summary>
        public bool IsDigit => key is >= Key.Digit0 and <= Key.Digit9;

        /// <summary>
        /// Gets a value indicating whether the key is an arrow key (up, down, left, or right).
        /// </summary>
        public bool IsArrow => key is >= Key.Up and <= Key.Right;

        /// <summary>
        /// Gets a value indicating whether the key is a modifier key on the left side of the keyboard.
        /// </summary>
        public bool IsLeftModifier => key is Key.LeftShift or Key.LeftCtrl or Key.LeftMeta or Key.LeftAlt;

        /// <summary>
        /// Gets a value indicating whether the key is a modifier key on the right side of the keyboard.
        /// </summary>
        public bool IsRightModifier => key is Key.RightShift or Key.RightCtrl or Key.RightMeta or Key.RightAlt;

        /// <summary>
        /// Gets a value indicating whether the key is a lock key (caps lock, num lock, or scroll lock).
        /// </summary>
        public bool IsLock => key is >= Key.CapsLock and <= Key.ScrollLock;

        /// <summary>
        /// Gets a value indicating whether the key is a digit key on the numeric keypad (0–9).
        /// </summary>
        public bool IsNumpadDigit => key is >= Key.Numpad0 and <= Key.Numpad9;
    }
}
