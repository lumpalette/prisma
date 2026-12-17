using System;

namespace Prisma.Core.Input;

/// <summary>
/// Represents a standard U.S. QWERTY keyboard.
/// </summary>
public sealed class Keyboard : InputDevice
{
    private const int SyntheticCount = 4;
    private const int SyntheticOffset = (int)Key.Count;

    private readonly KeyControl[] _keys = new KeyControl[(int)Key.Count];

    internal Keyboard(int nativeId)
        : base(new DeviceLayout(Digitals: SyntheticOffset + SyntheticCount), nativeId)
    {
        for (var i = Key.None + 1; i < Key.Count; i++)
        {
            _keys[(int)i] = AddControl(new KeyControl(this, i));
        }

        ShiftKey = AddControl(new ButtonControl(this, "Shift", "Shift", SyntheticOffset) { IsSynthetic = true });
        CtrlKey = AddControl(new ButtonControl(this, "Ctrl", "Ctrl", SyntheticOffset + 1) { IsSynthetic = true });
        MetaKey = AddControl(new ButtonControl(this, "Meta", "Meta", SyntheticOffset + 2) { IsSynthetic = true });
        AltKey = AddControl(new ButtonControl(this, "Alt", "Alt", SyntheticOffset + 3) { IsSynthetic = true });
    }

    private byte _modifiers;

    /// <summary>
    /// Gets a control representing the combination of <see cref="Key.LeftShift"/> and <see cref="Key.RightShift"/>.
    /// </summary>
    public ButtonControl ShiftKey { get; }

    /// <summary>
    /// Gets a control representing the combination of <see cref="Key.LeftCtrl"/> and <see cref="Key.RightCtrl"/>.
    /// </summary>
    public ButtonControl CtrlKey { get; }

    /// <summary>
    /// Gets a control representing the combination of <see cref="Key.LeftMeta"/> and <see cref="Key.RightMeta"/>.
    /// </summary>
    public ButtonControl MetaKey { get; }

    /// <summary>
    /// Gets a control representing the combination of <see cref="Key.LeftAlt"/> and <see cref="Key.RightAlt"/>.
    /// </summary>
    public ButtonControl AltKey { get; }

    /// <summary>
    /// Gets the <see cref="KeyControl"/> for the specified key.
    /// </summary>
    /// <param name="key">The key to access.</param>
    /// <returns>
    /// The <see cref="KeyControl"/> for the specified key.
    /// </returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="key"/> is unknown or invalid.</exception>
    public KeyControl this[Key key]
    {
        get
        {
            if (!key.IsValid)
            {
                throw new ArgumentOutOfRangeException(nameof(key), key, "Unknown or invalid key.");
            }

            return _keys[(int)key];
        }
    }

    internal void SetKey(Key key, bool pressed)
    {
        if (key.IsModifier)
        {
            int bit = key - Key.LeftShift;

            if (pressed)
            {
                _modifiers |= (byte)(1 << bit);
            }
            else
            {
                _modifiers &= (byte)~(1 << bit);
            }

            int pair = bit / 2;
            int mask = 0b11 << (bit & ~1);

            State.WriteDigital(SyntheticOffset + pair, (_modifiers & mask) != 0);
        }

        State.WriteDigital((int)key, pressed);
    }

    private protected override void OnStateCleared()
    {
        _modifiers = 0;
    }
}
