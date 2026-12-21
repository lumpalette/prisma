using Godot;
using System;

namespace Prisma.Core.Input;

/// <summary>
/// Serves as the base class for named input sources on an <see cref="InputDevice"/>.
/// </summary>
/// <remarks>
/// <para>
/// Controls are components of an <see cref="InputDevice"/> that emit values when the user interacts with them. The
/// type of these values depends on the specific control; for example, a button might emit a <see langword="bool"/>,
/// while a stick might emit a <see cref="Vector2"/>.
/// </para>
/// <para>
/// This class provides a common API for all types of controls. To access a control's value, use types derived from
/// <see cref="InputControl{TValue}"/> instead.
/// </para>
/// <para>
/// External code cannot extend this class; the types of controls are determined by the types of devices supported by
/// the system.
/// </para>
/// </remarks>
public abstract class InputControl
{
    private protected InputControl(InputDevice device, string name, string displayName = "")
    {
        Device = device;
        Name = name;
        DisplayName = (displayName.Length > 0) ? displayName : name;
    }

    /// <summary>
    /// Gets the device to which the control belongs.
    /// </summary>
    public InputDevice Device { get; }

    /// <summary>
    /// Gets the case-insensitive name that uniquely identifies the control on the device.
    /// </summary>
    public string Name { get; }

    /// <summary>
    /// Gets the name of the control that is displayed to the user.
    /// </summary>
    /// <remarks>
    /// The display name may change depending on the control type; for example, keys will display their name based on
    /// the current keyboard layout.
    /// </remarks>
    public virtual string DisplayName { get; }

    /// <summary>
    /// Gets the underlying type of the value emitted by the control.
    /// </summary>
    /// <remarks>
    /// This property can be used to determine the runtime type of <see cref="ValueAsObject"/>.
    /// </remarks>
    public abstract Type ValueType { get; }

    /// <summary>
    /// Gets the current raw value of the control since the last input update as an <see langword="object"/>.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Reading this value allocates memory due to boxing. To avoid this, cast this object to a concrete
    /// <see cref="InputControl{TValue}"/> and read <see cref="InputControl{TValue}.Value"/> instead.
    /// </para>
    /// <para>
    /// To determine the type of the returned value, use <see cref="ValueType"/>.
    /// </para>
    /// </remarks>
    public abstract object ValueAsObject { get; }

    /// <summary>
    /// Gets the intensity of the control, i.e., the extent to which the control is actuated.
    /// </summary>
    /// <value>
    /// A value in [0,1], or -1 if the strength is not meaningful for this type of control.
    /// </value>
    public abstract float Strength { get; }

    /// <summary>
    /// Gets a value indicating whether the control does not correspond to an actual, physical control on the device.
    /// </summary>
    public bool IsSynthetic { get; internal init; }

    /// <summary>
    /// Gets a value indicating whether the control produces values without user interaction.
    /// </summary>
    public abstract bool IsNoisy { get; }
}

/// <summary>
/// Provides statically typed access to the value of an <see cref="InputControl"/>.
/// </summary>
/// <typeparam name="TValue">The type of value emitted by the control.</typeparam>
public abstract class InputControl<TValue> : InputControl where TValue : struct
{
    private protected InputControl(InputDevice device, string name, string displayName = "")
        : base(device, name, displayName)
    {
    }

    /// <summary>
    /// Gets the raw value of the control since the last input update.
    /// </summary>
    public abstract TValue Value { get; }

    /// <inheritdoc/>
    public override Type ValueType => typeof(TValue);

    /// <remarks>
    /// Reading this value allocates memory due to boxing. Prefer using <see cref="Value"/> instead.
    /// </remarks>
    /// <inheritdoc cref="InputControl.ValueAsObject" path="/summary"/>
    public override object ValueAsObject => Value;
}
