using Godot;
using System;

namespace Prisma.Core.Input;

/// <summary>
/// Represents a PC mouse device.
/// </summary>
public sealed class Mouse : InputDevice
{
    // Digital controls (only buttons).
    private const int MaxDigitalCount = 10;

    // Analog controls.
    private const int PositionXIndex = 0;
    private const int PositionYIndex = 1;
    private const int MaxAnalogCount = 2;

    // Accumulator controls.
    private const int DeltaIndex = 0;
    private const int ScreenDeltaIndex = 1;
    private const int ScrollIndex = 2;
    private const int MaxAccumulatorCount = 3;

    /// <summary>
    /// Creates a new <see cref="Mouse"/> object with a unique ID assigned.
    /// </summary>
    public Mouse() : base(MaxDigitalCount, MaxAnalogCount, MaxAccumulatorCount)
    {
    }

    /// <summary>
    /// Gets the cursor position in pixels using viewport coordinates.
    /// </summary>
    public Vector2 Position => new(x: State.ReadAnalog(PositionXIndex), y: State.ReadAnalog(PositionYIndex));

    /// <summary>
    /// Gets the mouse displacement since the previous frame in pixels using viewport coordinates.
    /// </summary>
    /// <remarks>
    /// This value is scaled by the project's content scale factor so it matches the <see cref="Position"/>. For
    /// actions such as camera rotation or aiming, use <see cref="ScreenDelta"/> instead.
    /// </remarks>
    public Vector2 Delta => State.ReadAccumulator(DeltaIndex);

    /// <summary>
    /// Gets the mouse displacement since the previous frame in pixels using screen coordinates.
    /// </summary>
    public Vector2 ScreenDelta => State.ReadAccumulator(ScreenDeltaIndex);

    /// <summary>
    /// Gets the wheel movement accumulated during the current frame, in notches. The up direction = (0,-1).
    /// </summary>
    public Vector2 Scroll => State.ReadAccumulator(ScrollIndex);

    /// <summary>
    /// Determines whether the specified mouse button is currently pressed.
    /// </summary>
    /// <param name="button">Identifier for the button to query.</param>
    /// <returns>
    /// <see langword="true"/> if the button is currently pressed; otherwise, <see langword="false"/>.
    /// </returns>
    /// <exception cref="ArgumentException">Thrown if the <paramref name="button"/> is a mouse wheel.</exception>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Thrown if the <paramref name="button"/> does not correspond to a real button.
    /// </exception>
    public bool IsButtonPressed(MouseButton button)
    {
        if (IsButtonWheel(button))
        {
            throw new ArgumentException($"The mouse button correspond to a mouse wheel ({button}).");
        }

        if (!IsButtonValid(button))
        {
            throw new ArgumentOutOfRangeException(nameof(button), button, $"Unknown mouse button.");
        }

        return State.ReadDigital((int)button);
    }

    // These return true if the button state changes.
    internal bool PressButton(MouseButton button) => State.WriteDigital((int)button, true);

    internal bool ReleaseButton(MouseButton button) => State.WriteDigital((int)button, false);

    // Returns true if a non-zero amount of notches in any direction were added.
    internal bool AddScroll(Vector2 notches) => State.Accumulate(ScrollIndex, notches);

    // Returns true if the cursor position or accumulated movement changed.
    internal bool Move(Vector2 position, Vector2 delta, Vector2 screenDelta)
    {
        var moved = false;

        moved |= State.Accumulate(DeltaIndex, delta);
        moved |= State.Accumulate(ScreenDeltaIndex, screenDelta);

        moved |= State.WriteAnalog(PositionXIndex, position.X);
        moved |= State.WriteAnalog(PositionYIndex, position.Y);

        return moved;
    }

    internal static bool IsButtonWheel(MouseButton button)
        => button is >= MouseButton.WheelUp and <= MouseButton.WheelRight;

    internal static bool IsButtonValid(MouseButton button)
        => button is > MouseButton.None and < (MouseButton)MaxDigitalCount;

    // Gets the direction of the specified mouse wheel, where up = (0,-1).
    internal static Vector2 GetWheelDirection(MouseButton wheel)
    {
        return wheel switch
        {
            MouseButton.WheelUp => Vector2.Up,
            MouseButton.WheelDown => Vector2.Down,
            MouseButton.WheelLeft => Vector2.Left,
            MouseButton.WheelRight => Vector2.Right,
            _ => Vector2.Zero,
        };
    }
}
