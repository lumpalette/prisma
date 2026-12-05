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
    /// Creates a new <see cref="Mouse"/> object with an assigned unique ID.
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
    /// Sets the state of the specified button as pressed.
    /// </summary>
    /// <param name="button">The button to press.</param>
    /// <returns>
    /// <see langword="true"/> if the state of the button changed; otherwise, <see langword="false"/>.
    /// </returns>
    public bool Press(MouseButton button) => SetButtonState(button, true);

    /// <summary>
    /// Sets the state of the specified button as released.
    /// </summary>
    /// <param name="button">The button to release.</param>
    /// <returns>
    /// <see langword="true"/> if the state of the button changed; otherwise, <see langword="false"/>.
    /// </returns>
    public bool Release(MouseButton button) => SetButtonState(button, false);

    /// <summary>
    /// Scrolls the mouse wheel in the specified direction by a specific amount.
    /// </summary>
    /// <param name="wheel">The direction of the wheel scroll.</param>
    /// <param name="factor">The amount of scroll to add.</param>
    /// <returns>
    /// <see langword="true"/> if the wheel scrolled by a non-zero amount; otherwise, <see langword="false"/>.
    /// </returns>
    public bool AddScroll(MouseButton wheel, float factor)
    {
        var direction = GetWheelDirection(wheel);

        if (direction.IsZeroApprox())
        {
            return false;
        }

        return State.Accumulate(ScrollIndex, direction * (factor > 0.0F ? factor : 1.0F));
    }

    /// <summary>
    /// Updates the cursor position and adds to the movement accumulated in this frame.
    /// </summary>
    /// <param name="position">The cursor position, in viewport coordinates.</param>
    /// <param name="delta">The displacement since the previous event, in viewport coordinates.</param>
    /// <param name="screenDelta">The displacement since the previous event, in screen coordinates.</param>
    /// <returns>
    /// <see langword="true"/> if the position or accumulated movement changed; otherwise, <see langword="false"/>.
    /// </returns>
    public bool Move(Vector2 position, Vector2 delta, Vector2 screenDelta)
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
        return index > 0 && State.WriteDigital(index, state);
    }

    // Returns true if the specified button corresponds to one of the mouse wheel constants.
    internal static bool IsButtonWheel(MouseButton wheel)
        => wheel is MouseButton.WheelUp
        or MouseButton.WheelDown
        or MouseButton.WheelLeft
        or MouseButton.WheelRight;

    // Converts the specified button into a digital control index.
    private static int ButtonToIndex(MouseButton button)
    {
        if (button == MouseButton.None || IsButtonWheel(button))
        {
            return -1;
        }

        var index = (int)button;
        return index < MaxButtonCount ? index : -1;
    }

    // Gets the direction of the wheel as a 2D vector. Uses the rendering coordinate system, where up = (0,-1).
    private static Vector2 GetWheelDirection(MouseButton wheel) => wheel switch
    {
        MouseButton.WheelUp => Vector2.Down,
        MouseButton.WheelDown => Vector2.Up,
        MouseButton.WheelLeft => Vector2.Left,
        MouseButton.WheelRight => Vector2.Right,
        _ => Vector2.Zero,
    };
}
