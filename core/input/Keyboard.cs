namespace Prisma.Core.Input;

/// <summary>
/// Represents a standard 101/102-key US QWERTY keyboard.
/// </summary>
public sealed class Keyboard : InputDevice
{
    internal Keyboard(int nativeId)
        : base(new DeviceLayout { Digitals = 520 }, nativeId)
    {
    }
}
