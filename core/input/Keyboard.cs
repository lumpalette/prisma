using System.ComponentModel;

namespace Prisma.Core.Input;

/// <summary>
/// Represents a standard US QWERTY keyboard.
/// </summary>
/// <remarks>
/// <para>
/// The name and position of the keys are based on the US QWERTY keyboard layout, which means that the keys are
/// agnostic to the user's actual keyboard layout. To obtain the name of a specific key corresponding to the current
/// keyboard layout, use the <see cref="KeyControl.DisplayName"/> property.
/// </para>
/// <para>
/// The keyboard includes a <see cref="KeyControl"/> for each valid key in the <see cref="KeyCode"/> enumeration,
/// regardless of whether or not the hardware possesses the corresponding key.
/// </para>
/// </remarks>
public sealed class Keyboard : InputDevice, IVirtualizableDevice<Keyboard>
{
    private const int SynthCount = 4; // Shift, Ctrl, Alt and Meta.
    private const int SynthOffset = (int)KeyCode.Count;

    private readonly KeyControl[] _keys = new KeyControl[SynthOffset + SynthCount];

    private byte _modifierState;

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

        State.Released += ClearModifiers;
        State.Reset += ClearModifiers;
    }

    /// <summary>
    /// Gets a button for either the left or right <c>Shift</c> key.
    /// </summary>
    public ButtonControl ShiftKey { get; }

    /// <summary>
    /// Gets a button for either the left or right <c>Ctrl</c> key.
    /// </summary>
    public ButtonControl CtrlKey { get; }

    /// <summary>
    /// Gets a button for either the left or right <c>Alt</c> key.
    /// </summary>
    public ButtonControl AltKey { get; }

    /// <summary>
    /// Gets a button for either the left or right <c>Meta</c> key.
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
    /// <exception cref="InvalidEnumArgumentException">
    /// <paramref name="key"/> is invalid or does not correspond to an actual key.
    /// </exception>
    public KeyControl this[KeyCode key]
    {
        get
        {
            if (key is <= KeyCode.None or >= KeyCode.Count)
            {
                throw new InvalidEnumArgumentException(nameof(key), (int)key, typeof(KeyCode));
            }

            return _keys[(int)key];
        }
    }

    internal void SetKeyPressed(KeyCode key, bool pressed)
    {
        if (key is <= KeyCode.None or >= KeyCode.Count)
        {
            return;
        }

        if (key is >= KeyCode.LeftShift and <= KeyCode.RightMeta)
        {
            int offset = key - KeyCode.LeftShift;

            if (pressed)
            {
                _modifierState |= (byte)(1 << offset);
            }
            else
            {
                _modifierState &= (byte)~(1 << offset);
            }

            State.WriteDigital(SynthOffset + (offset >> 1), (_modifierState & (0b11 << (offset & ~1))) != 0);
        }

        State.WriteDigital((int)key, pressed);
    }

    internal override void HandleEvent(in Event e)
    {
        if (e.Type == EventType.Digital)
        {
            SetKeyPressed((KeyCode)e.ControlIndex, e.Data1 == 1.0F);
        }
    }

    private void ClearModifiers()
    {
        _modifierState = 0;
    }

    static Keyboard IVirtualizableDevice<Keyboard>.Instantiate(int id, int nativeId, string name)
    {
        return new Keyboard(id, nativeId, name);
    }
}
