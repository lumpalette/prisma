using Godot;
using System;

namespace Prisma.Core.Input;

/// <summary>
/// Represents a game controller device using the standard SDL button and axis layout.
/// </summary>
public sealed class Joypad : InputDevice
{
    private const int MaxDigitalCount = (int)JoyButton.SdlMax;
    private const int MaxAnalogCount = (int)JoyAxis.SdlMax;

    /// <summary>
    /// Creates a new <see cref="Joypad"/> object with a unique ID assigned.
    /// </summary>
    public Joypad() : base(MaxDigitalCount, MaxAnalogCount, 0)
    {
    }

    /// <summary>
    /// Gets the raw position of the left thumbstick.
    /// </summary>
    public Vector2 LeftStick
        => new(x: State.ReadAnalog((int)JoyAxis.LeftX), y: State.ReadAnalog((int)JoyAxis.LeftY));

    /// <summary>
    /// Gets the raw position of the right thumbstick.
    /// </summary>
    public Vector2 RightStick
        => new(x: State.ReadAnalog((int)JoyAxis.RightX), y: State.ReadAnalog((int)JoyAxis.RightY));

    /// <summary>
    /// Gets the position of the left trigger button as a value in [0,1].
    /// </summary>
    public float LeftTrigger => State.ReadAnalog((int)JoyAxis.TriggerLeft);

    /// <summary>
    /// Gets the position of the right trigger button as a value in [0,1].
    /// </summary>
    public float RightTrigger => State.ReadAnalog((int)JoyAxis.TriggerRight);

    /// <summary>
    /// Gets the direction of the D-Pad, where the up direction = (0,-1).
    /// </summary>
    public Vector2I DPad
    {
        get
        {
            var dpadU = State.ReadDigital((int)JoyButton.DpadUp);
            var dpadR = State.ReadDigital((int)JoyButton.DpadRight);
            var dpadD = State.ReadDigital((int)JoyButton.DpadDown);
            var dpadL = State.ReadDigital((int)JoyButton.DpadLeft);

            return new((dpadR ? 1 : 0) - (dpadL ? 1 : 0), (dpadD ? 1 : 0) - (dpadU ? 1 : 0));
        }
    }

    /// <summary>
    /// Determines whether the specified joypad button is currently pressed.
    /// </summary>
    /// <param name="button">Identifier for the button to query.</param>
    /// <returns>
    /// <see langword="true"/> if the button is currently pressed; otherwise, <see langword="false"/>.
    /// </returns>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Thrown if the <paramref name="button"/> does not correspond to a real button.
    /// </exception>
    public bool IsButtonPressed(JoyButton button)
    {
        if (!IsButtonValid(button))
        {
            throw new ArgumentOutOfRangeException(nameof(button), button, "Unknown or unsupported button.");
        }

        return State.ReadDigital((int)button);
    }

    /// <summary>
    /// Gets the position of the specified joypad axis.
    /// </summary>
    /// <param name="axis">Identifier for the axis to query.</param>
    /// <returns>The axis position, see remarks for details.</returns>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Thrown if the <paramref name="axis"/> does not correspond to a real axis.
    /// </exception>
    /// <remarks>
    /// <para>
    /// The returned value is in [-1,1] for thumbstick axes, or [0,1] for triggers.
    /// </para>
    /// <para>
    /// For thumbstick axes, the up direction = (0,-1).
    /// </para>
    /// </remarks>
    public float GetAxisValue(JoyAxis axis)
    {
        if (!IsAxisValid(axis))
        {
            throw new ArgumentOutOfRangeException(nameof(axis), axis, "Unknown or unsupported axis.");
        }

        return State.ReadAnalog((int)axis);
    }

    // Returns true if button state changes.
    internal bool PressButton(JoyButton button) => State.WriteDigital((int)button, true);

    internal bool ReleaseButton(JoyButton button) => State.WriteDigital((int)button, false);

    // Returns true if the axis position changes.
    internal bool MoveAxis(JoyAxis axis, float value) => State.WriteAnalog((int)axis, value);

    internal static bool IsButtonValid(JoyButton button)
        => button is > JoyButton.Invalid and < (JoyButton)MaxDigitalCount;

    internal static bool IsAxisValid(JoyAxis axis)
        => axis is > JoyAxis.Invalid and < (JoyAxis)MaxAnalogCount;
}
