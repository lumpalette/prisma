using Godot;

namespace Prisma.Core.Input;

/// <summary>
/// Represents a standard US QWERTY PC keyboard device.
/// </summary>
public sealed class Keyboard : InputDevice
{
    // Godot represents its Key enum by categorizing keys into printable, special (enter, shift, etc.) and modifier
    // keys. To store their state in DeviceState, two pages of 256 keys each are defined to separate printable keys
    // from special keys; keys with modifiers applied are not stored.
    private const int PageSize = 256;

    private readonly DeviceState _state = new(PageSize * 2, 0, 0);

    /// <summary>
    /// Gets the state of the specified key.
    /// </summary>
    /// <param name="key">The key to get its state.</param>
    /// <returns>The state of the key.</returns>
    /// <remarks>
    /// Keys with modifiers applied always return <see langword="false"/>.
    /// </remarks>
    public bool this[Key key]
    {
        get
        {
            var index = KeyToIndex(key);
            return index >= 0 && _state.ReadDigital(index);
        }
    }

    /// <summary>
    /// Sets the state of the specified key as pressed.
    /// </summary>
    /// <param name="key">The key to press.</param>
    /// <returns><see langword="true"/> if the state of the key changed; otherwise, <see langword="false"/>.</returns>
    /// <remarks>
    /// The method does nothing and returns <see langword="false"/> if the key has modifiers applied.
    /// </remarks>
    public bool Press(Key key) => SetState(key, true);

    /// <summary>
    /// Sets the state of the specified key as released.
    /// </summary>
    /// <param name="key">The key to release.</param>
    /// <returns><see langword="true"/> if the state of the key changed; otherwise, <see langword="false"/>.</returns>
    /// <remarks>
    /// The method does nothing and returns <see langword="false"/> if the key has modifiers applied.
    /// </remarks>
    public bool Release(Key key) => SetState(key, false);

    /// <summary>
    /// Releases all keys pressed on the keyboard.
    /// </summary>
    public override void Reset() => _state.Reset();

    private bool SetState(Key key, bool state)
    {
        var index = KeyToIndex(key);
        return index >= 0 && _state.WriteDigital(index, state);
    }

    // Converts the specified key into a unique index within the corresponding page. Returns -1 for invalid keys.
    private static int KeyToIndex(Key key)
    {
        var code = (long)key;

        // Events without keycode information or keys with modifiers applied are considered invalid.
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
