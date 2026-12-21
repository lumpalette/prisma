using System;

namespace Prisma.Core.Input;

/// <summary>
/// Represents a standard US QWERTY keyboard.
/// </summary>
public sealed class Keyboard : InputDevice
{
    private const int SynthCount = 4; // Shift, Ctrl, Alt and Meta.
    private const int SynthOffset = (int)KeyCode.Count;

    private readonly KeyControl[] _keys = new KeyControl[SynthOffset + SynthCount];

    internal Keyboard(int id, int nativeId, string name)
        : base(id, nativeId, name, digitals: SynthOffset + SynthCount)
    {
        for (var i = KeyCode.None + 1; i < KeyCode.Count; i++)
        {
            _keys[(int)i] = AddControl(new KeyControl(this, i));
        }

        ShiftKey = AddControl(new ButtonControl(this, SynthOffset, "Shift") { IsSynthetic = true });
        CtrlKey = AddControl(new ButtonControl(this, SynthOffset + 1, "Ctrl") { IsSynthetic = true });
        AltKey = AddControl(new ButtonControl(this, SynthOffset + 2, "Alt") { IsSynthetic = true });
        MetaKey = AddControl(new ButtonControl(this, SynthOffset + 3, "Meta") { IsSynthetic = true });
        AnyKey = AddControl(new AnyButtonControl(this, "Any", "Any Key") { IsSynthetic = true });
    }

    /// <summary>
    /// Gets a button for the combination of the left and right <c>Shift</c> keys
    /// </summary>
    public ButtonControl ShiftKey { get; }

    /// <summary>
    /// Gets a button for the combination of the left and right <c>Ctrl</c> keys.
    /// </summary>
    public ButtonControl CtrlKey { get; }

    /// <summary>
    /// Gets a button for the combination of the left and right <c>Alt</c> keys.
    /// </summary>
    public ButtonControl AltKey { get; }

    /// <summary>
    /// Gets a button for the combination of the left and right <c>Meta</c> keys.
    /// </summary>
    public ButtonControl MetaKey { get; }

    /// <summary>
    /// Gets a button that is actuated when any key on the keyboard is pressed.
    /// </summary>
    public AnyButtonControl AnyKey { get; }

    /// <summary>
    /// Gets the <see cref="KeyControl"/> for the specified key.
    /// </summary>
    /// <param name="key">The key associated with the control to access.</param>
    /// <returns>A <see cref="KeyControl"/> for the specified key.</returns>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="key"/> is invalid or does not correspond to an actual key.
    /// </exception>
    public KeyControl this[KeyCode key]
    {
        get
        {
            if (key is <= KeyCode.None or >= KeyCode.Count)
            {
                throw new ArgumentOutOfRangeException(nameof(key), key, "Invalid or unknown key.");
            }

            return _keys[(int)key];
        }
    }
}
