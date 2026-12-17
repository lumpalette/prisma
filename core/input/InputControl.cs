namespace Prisma.Core.Input;

/// <summary>
/// Represents a named source of input from an <see cref="InputDevice"/>.
/// </summary>
/// <remarks>
/// <para>
/// A control is a component of an <see cref="InputDevice"/> that emits values to the system when the user interacts
/// with it. Each control is uniquely identified on its device by its name.
/// </para>
/// <para>
/// Each type of control can handle a different type of value. This class provides a common interface for all controls;
/// to access their typed value, use types derived from <see cref="InputControl{T}"/> instead.
/// </para>
/// <para>
/// The system supports a fixed set of control types; external code cannot define custom subclasses.
/// </para>
/// </remarks>
public abstract class InputControl
{
    private protected InputControl(InputDevice device, string name, string displayName)
    {
        Device = device;
        Name = name;
        DisplayName = displayName;
    }

    /// <summary>
    /// Gets the device to which the control belongs.
    /// </summary>
    public InputDevice Device { get; }

    /// <summary>
    /// Gets the name of the control that uniquely identifies it on the device, case-sensitive.
    /// </summary>
    public string Name { get; }

    /// <summary>
    /// Gets the name of the control that is displayed to the user.
    /// </summary>
    public virtual string DisplayName { get; }

    /// <summary>
    /// Gets the intensity of the control, i.e., the extent to which the control is actuated.
    /// </summary>
    /// <value>
    /// A value in [0,1], or -1 if the strength is not meaningful for this type of control.
    /// </value>
    public virtual float Strength => -1;

    /// <summary>
    /// Gets a value indicating whether the control does not correspond to an actual, physical control on the device.
    /// </summary>
    public bool IsSynthetic { get; internal init; }

    /// <summary>
    /// Gets a value indicating whether the control produces values without user interaction.
    /// </summary>
    public bool IsNoisy { get; internal init; }
}

/// <summary>
/// Represents an <see cref="InputControl"/> that provides strongly typed access to its value.
/// </summary>
/// <typeparam name="T">The type of value captured by the control.</typeparam>
public abstract class InputControl<T> : InputControl where T : struct
{
    private protected InputControl(InputDevice device, string name, string displayName)
        : base(device, name, displayName)
    {
    }

    /// <summary>
    /// Gets the raw value of the control since the last input received.
    /// </summary>
    public abstract T Value { get; }
}
