using Godot;
using System;

namespace Prisma.Core.Input;

/// <summary>
/// Represents a standard US QWERTY PC keyboard device.
/// </summary>
public sealed class Keyboard : InputDevice
{
    // Godot categorizes its Key enum into printable, special (Enter, Shift, etc.), and modifier keys. To store their
    // state in DeviceState, two pages of 256 keys each are defined to separate printable keys from special keys; keys
    // with modifiers applied are not stored.
    private const int PageSize = 256;
    private const int PrintablePage = 0;
    private const int SpecialPage = PageSize;
    private const int MaxDigitalCount = PageSize * 2;

    /// <summary>
    /// Creates a new <see cref="Keyboard"/> object with a unique ID assigned.
    /// </summary>
    public Keyboard() : base(MaxDigitalCount, 0, 0)
    {
    }

    /// <summary>
    /// Determines whether the specified key is currently pressed.
    /// </summary>
    /// <param name="key">Identifier for the key to query.</param>
    /// <returns><see langword="true"/> if the key is currently pressed; otherwise, <see langword="false"/>.</returns>
    /// <exception cref="ArgumentException">Thrown if the <paramref name="key"/> has modifiers applied.</exception>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Thrown if the <paramref name="key"/> does not correspond to a real key.
    /// </exception>
    public bool this[Key key]
    {
        get
        {
            if (HasModifiers(key))
            {
                throw new ArgumentException($"Cannot query keys that have modifiers applied ('{key}').");
            }

            if (!IsMappable(key))
            {
                throw new ArgumentOutOfRangeException(nameof(key), key, $"Unknown or unsupported key.");
            }

            return State.ReadDigital(KeyToIndex(key));
        }
    }

    // Returns true when the key state actually changes.
    internal bool Press(Key key) => State.WriteDigital(KeyToIndex(key), true);

    internal bool Release(Key key) => State.WriteDigital(KeyToIndex(key), false);

    internal static bool HasModifiers(Key key) => ((long)key & ~(long)KeyModifierMask.CodeMask) != 0;

    // Determines whether the specified key can be mapped to any of the pages.
    internal static bool IsMappable(Key key)
    {
        if (HasModifiers(key))
        {
            return false;
        }

        return GetKeyPageOffset(key) is > 0 and < PageSize;
    }

    // Gets the page offset of the specified key. Only valid if the key is mappable.
    private static int GetKeyPageOffset(Key key) => (int)key & ~(int)Key.Special;

    // Maps a key to a unique index within the page it belongs to.
    private static int KeyToIndex(Key key)
    {
        var code = (long)key;
        var page = (code & (long)Key.Special) != 0 ? SpecialPage : PrintablePage;

        return page + GetKeyPageOffset(key);
    }
}
