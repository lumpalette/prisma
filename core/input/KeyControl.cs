using Godot;

namespace Prisma.Core.Input;

/// <summary>
/// A control representing a <see cref="Keyboard"/> key.
/// </summary>
public sealed class KeyControl : ButtonControl
{
    // DisplayServer.keyboard_get_label_from_physical() is only supported in PC because fhuefhuehfh stupid.
    private static readonly bool s_canQueryKeyLabels = OS.HasFeature("pc");

    internal KeyControl(Keyboard device, KeyCode key)
        : base(device, (int)key, key.ToString())
    {
        Key = key;
    }

    /// <summary>
    /// Gets the key that the control represents.
    /// </summary>
    public KeyCode Key { get; }

    /// <summary>
    /// Gets the name of the key based on the user's current keyboard layout.
    /// </summary>
    /// <remarks>
    /// Due to engine limitations, the keyboard layout can only be queried on PC; for other platforms, a US QWERTY
    /// layout is assumed.
    /// </remarks>
    public override string DisplayName
    {
        get
        {
            var key = KeyCodeConverter.ToKey(Key);
            var label = Godot.Key.None;

            if (s_canQueryKeyLabels)
            {
                label = DisplayServer.KeyboardGetLabelFromPhysical(key);
            }

            string labelText = OS.GetKeycodeString((label != Godot.Key.None) ? label : key);

            if (Key is KeyCode.LeftShift or KeyCode.LeftCtrl or KeyCode.LeftAlt or KeyCode.LeftMeta)
            {
                return "Left " + labelText;
            }

            if (Key is KeyCode.RightShift or KeyCode.RightCtrl or KeyCode.RightAlt or KeyCode.RightMeta)
            {
                return "Right " + labelText;
            }

            return labelText;
        }
    }
}
