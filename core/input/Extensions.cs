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
    }
}
