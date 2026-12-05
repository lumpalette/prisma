using Godot;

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

    /// <summary>
    /// Creates a new <see cref="Keyboard"/> object with an assigned unique ID.
    /// </summary>
    public Keyboard() : base(PageSize * 2, 0, 0)
    {
    }

    /// <summary>
    /// Gets the state of the specified key.
    /// </summary>
    /// <param name="key">The key to get its state.</param>
    /// <returns><see langword="true"/> if the key is pressed; otherwise, <see langword="false"/>.</returns>
    /// <remarks>
    /// Always returns <see langword="false"/> for invalid keys or keys with modifiers applied.
    /// </remarks>
    public bool this[Key key]
    {
        get
        {
            var index = KeyToIndex(key);
            return index >= 0 && State.ReadDigital(index);
        }
    }

    // Returns true when the key is valid and its state actually changes.
    internal bool Press(Key key) => SetState(key, true);

    internal bool Release(Key key) => SetState(key, false);

    private bool SetState(Key key, bool state)
    {
        var index = KeyToIndex(key);
        return index >= 0 && State.WriteDigital(index, state);
    }

    // Maps a key to a unique index within its corresponding page. Returns -1 for invalid keys or keys with modifiers.
    private static int KeyToIndex(Key key)
    {
        var code = (long)key;

        if (code == 0L || (code & ~(long)KeyModifierMask.CodeMask) != 0)
        {
            return -1;
        }

        var special = (code & (long)Key.Special) != 0;
        var offset = code & ~(long)Key.Special;

        if (offset > PageSize - 1)
        {
            return -1;
        }

        const int PrintablePage = 0;
        const int SpecialPage = PageSize;

        return (special ? SpecialPage : PrintablePage) + (int)offset;
    }
}
