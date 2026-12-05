using Godot;

namespace Prisma.Core.Input;

/// <summary>
/// Represents a PC mouse device.
/// </summary>
public sealed class Mouse : InputDevice
{
    // Digital controls (only buttons).
    private const int MaxButtonCount = 10;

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
    public Mouse() : base(MaxButtonCount, MaxAnalogCount, MaxAccumulatorCount)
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
    /// Gets the wheel movement accumulated during the current frame, in notches.
    /// </summary>
    public Vector2 Scroll => State.ReadAccumulator(ScrollIndex);

    /// <summary>
    /// Determines whether the specified <see cref="MouseButton"/> is currently pressed.
    /// </summary>
    /// <param name="button">The button to query.</param>
    /// <returns><see langword="true"/> if the button is pressed; otherwise, <see langword="false"/>.</returns>
    /// <remarks>
    /// Always returns <see langword="false"/> for mouse wheels and invalid buttons.
    /// </remarks>
    public bool IsButtonPressed(MouseButton button)
    {
        var index = ButtonToIndex(button);
        return index >= 0 && State.ReadDigital(index);
    }

    // Returns true when the button is valid and its state actually changes.
    internal bool PressButton(MouseButton button) => SetButtonState(button, true);

    internal bool ReleaseButton(MouseButton button) => SetButtonState(button, false);

    // Returns true if the wheel button corresponds to an actual wheel.
    internal bool AddScroll(MouseButton wheel, float factor)
    {
        var direction = GetWheelDirection(wheel);

        if (direction.IsZeroApprox())
        {
            return false;
        }

        return State.Accumulate(ScrollIndex, direction * (factor > 0.0F ? factor : 1.0F));
    }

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

    private bool SetButtonState(MouseButton button, bool state)
    {
        var index = ButtonToIndex(button);
        return index >= 0 && State.WriteDigital(index, state);
    }

    internal static bool IsButtonWheel(MouseButton wheel)
        => wheel is MouseButton.WheelUp
        or MouseButton.WheelDown
        or MouseButton.WheelLeft
        or MouseButton.WheelRight;

    // Converts a mouse button constant into its numerical value. Returns -1 if the button is invalid or a wheel.
    private static int ButtonToIndex(MouseButton button)
    {
        if (button == MouseButton.None || IsButtonWheel(button))
        {
            return -1;
        }

        var index = (int)button;
        return index < MaxButtonCount ? index : -1;
    }

    // Gets the wheel direction, defining the up direction as (0,1).
    private static Vector2 GetWheelDirection(MouseButton wheel) => wheel switch
    {
        MouseButton.WheelUp => Vector2.Down,
        MouseButton.WheelDown => Vector2.Up,
        MouseButton.WheelLeft => Vector2.Left,
        MouseButton.WheelRight => Vector2.Right,
        _ => Vector2.Zero,
    };
}
