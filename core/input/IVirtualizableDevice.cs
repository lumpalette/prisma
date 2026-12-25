namespace Prisma.Core.Input;

/// <summary>
/// Identifies a type of <see cref="InputDevice"/> that can be added to the input system as a virtual device.
/// </summary>
/// <typeparam name="TSelf">The type of device to make virtualizable.</typeparam>
public interface IVirtualizableDevice<TSelf>
    where TSelf : InputDevice, IVirtualizableDevice<TSelf>
{
    internal static abstract TSelf Instantiate(int id, int nativeId, string name);
}
