namespace Prisma.Core.Input;

/// <summary>
/// A control that represents a button that is actuated when any button on the device is actuated.
/// </summary>
public sealed class AnyButtonControl : ButtonControl
{
    internal AnyButtonControl(InputDevice device, string name, string displayName = "")
        : base(device, -1, name, displayName)
    {
    }

    /// <summary>
    /// Gets a value indicating whether at least one button is pressed as of the last input update.
    /// </summary>
    public override bool Value => Device.State.ReadAnyDigital();

    /// <summary>
    /// Gets a value indicating whether any button was pressed during the last input update.
    /// </summary>
    /// <remarks>
    /// This property returns <see langword="true"/> when any button is pressed, even if another was already pressed.
    /// </remarks>
    public override bool WasJustPressed => Device.State.ReadAnyRisingEdge();

    /// <summary>
    /// Gets a value indicating whether any button was released during the last input update.
    /// </summary>
    /// <remarks>
    /// This property returns <see langword="true"/> when any button is released, even if another is currently pressed.
    /// </remarks>
    public override bool WasJustReleased => Device.State.ReadAnyFallingEdge();
}
