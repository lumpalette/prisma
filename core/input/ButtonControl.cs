namespace Prisma.Core.Input;

/// <summary>
/// Represents a button with two discrete states: pressed and released.
/// </summary>
public class ButtonControl : InputControl<bool>
{
    private readonly int _index;

    internal ButtonControl(InputDevice device, string name, string displayName, int index)
        : base(device, name, displayName)
    {
        _index = index;
    }

    /// <summary>
    /// Gets a value indicating whether the button transitioned from released to pressed during the last input update.
    /// </summary>
    /// <value><see langword="true"/> if the button was pressed; otherwise, <see langword="false"/>.</value>
    public bool WasPressedThisFrame => Device.State.ReadRisingEdge(_index);

    /// <summary>
    /// Gets a value indicating whether the button transitioned from pressed to released during the last input update.
    /// </summary>
    /// <value><see langword="true"/> if the button was released; otherwise, <see langword="false"/>.</value>
    public bool WasReleasedThisFrame => Device.State.ReadFallingEdge(_index);

    /// <summary>
    /// Gets a value indicating whether the button is currently pressed as of the last input update.
    /// </summary>
    /// <value><see langword="true"/> if the button is pressed; otherwise, <see langword="false"/>.</value>
    public override bool Value => Device.State.ReadDigital(_index);

    /// <summary>
    /// Gets either <c>0.0</c> or <c>1.0</c>, depending on whether the button is released or pressed respectively.
    /// </summary>
    public override float Strength => Value ? 1.0F : 0.0F;
}
