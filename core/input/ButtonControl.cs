namespace Prisma.Core.Input;

/// <summary>
/// A control representing a button with two states: pressed and released.
/// </summary>
public class ButtonControl : InputControl<bool>
{
    private readonly int _stateIndex;

    internal ButtonControl(InputDevice device, int stateIndex, string name, string displayName = "")
        : base(device, name, displayName)
    {
        _stateIndex = stateIndex;
    }

    /// <remarks>
    /// This property is an alias for <see cref="Value"/> provided for readability.
    /// </remarks>
    /// <inheritdoc cref="Value" path="/summary"/>
    public bool IsPressed => Value;

    /// <summary>
    /// Gets a value indicating whether the button was pressed during the last input update.
    /// </summary>
    public virtual bool WasJustPressed => Device.State.ReadRisingEdge(_stateIndex);

    /// <summary>
    /// Gets a value indicating whether the button was released during the last input update.
    /// </summary>
    public virtual bool WasJustReleased => Device.State.ReadFallingEdge(_stateIndex);

    /// <summary>
    /// Gets a value indicating whether the button is pressed as of the last input update.
    /// </summary>
    /// <remarks>
    /// Consider using <see cref="IsPressed"/> for improved readability.
    /// </remarks>
    public override bool Value => Device.State.ReadDigital(_stateIndex);

    /// <summary>
    /// Gets <c>1.0F</c> if the button is pressed, or <c>0.0F</c> if the button is released.
    /// </summary>
    public override float Strength => Value ? 1.0F : 0.0F;

    /// <value>Always <see langword="false"/>.</value>
    /// <inheritdoc cref="InputControl.IsNoisy" path="/summary"/>
    public override bool IsNoisy => false;
}
