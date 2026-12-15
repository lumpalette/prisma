using Godot;

namespace Prisma.Core.Input;

/// <summary>
/// Represents a key on a <see cref="Keyboard"/>.
/// </summary>
public sealed class KeyControl : ButtonControl
{
    // DisplayServer.keyboard_get_label_from_physical() is only supported in PC because fhuefhuehfh stupid.
    private static readonly bool s_canQueryLabels = OS.HasFeature("pc");

    internal KeyControl(InputDevice device, int index, Key key, KeyLocation location)
        : base(device, GetKeyName(key, location), string.Empty, index)
    {
        Key = key;
        Location = location;
    }

    /// <summary>
    /// Gets the physical keycode that represents the control.
    /// </summary>
    public Key Key { get; }

    /// <summary>
    /// Gets the side on which the key is located, if it has left and right versions.
    /// </summary>
    /// <remarks>
    /// For keys with only one version, this always returns <see cref="KeyLocation.Unspecified"/>. For keys with left
    /// and right versions, the same value is used to indicate a combination of both sides.
    /// </remarks>
    public KeyLocation Location { get; }

    /// <summary>
    /// Gets the name of the key based on the user's current keyboard layout.
    /// </summary>
    /// <remarks>
    /// Due to engine limitations, the keyboard layout can only be queried on PC; for other platforms, a 101/102-key US
    /// QWERTY layout is assumed.
    /// </remarks>
    public override string DisplayName
    {
        get
        {
            Key label = s_canQueryLabels ? DisplayServer.KeyboardGetLabelFromPhysical(Key) : Key;

            // I don't even know if this is correct or I'm just dumb, but hopefully is not the latter.
            string labelText = OS.GetKeycodeString((label != Key.None) ? label : Key);

            if (Location == KeyLocation.Unspecified)
            {
                return labelText;
            }

            return $"{Location} {labelText}";
        }
    }

    private static string GetKeyName(Key key, KeyLocation location)
    {
        if (location == KeyLocation.Unspecified)
        {
            return key.ToString();
        }

        return location.ToString() + key.ToString();
    }
}
