using Godot;
using GodotKey = Godot.Key;

namespace Prisma.Core.Input;

/// <summary>
/// Represents a key on a <see cref="Keyboard"/>.
/// </summary>
public sealed class KeyControl : ButtonControl
{
    // DisplayServer.keyboard_get_label_from_physical() is only supported in PC because fhuefhuehfh stupid.
    private static readonly bool s_canQueryLabels = OS.HasFeature("pc");

    internal KeyControl(Keyboard keyboard, Key key)
        : base(keyboard, key.ToString(), string.Empty, (int)key)
    {
        Key = key;
    }

    /// <summary>
    /// Gets the physical key that the control represents.
    /// </summary>
    public Key Key { get; }

    /// <summary>
    /// Gets the name of the key based on the user's current keyboard layout.
    /// </summary>
    /// <remarks>
    /// Due to engine limitations, the keyboard layout can only be queried on PC; for other platforms, a U.S. QWERTY
    /// layout is assumed.
    /// </remarks>
    public override string DisplayName
    {
        get
        {
            GodotKey key = KeyGodotConverter.KeyToGodot(Key);
            GodotKey label = s_canQueryLabels ? DisplayServer.KeyboardGetLabelFromPhysical(key) : GodotKey.None;

            string labelText = OS.GetKeycodeString((label != GodotKey.None) ? label : key);

            if (Key.IsModifier)
            {
                return (Key.IsLeftModifier ? "Left " : "Right ") + labelText;
            }

            return labelText;
        }
    }
}
