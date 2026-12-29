namespace Prisma.Core.Input;

/// <summary>
/// Represents an input event that can be queued to update the state of a <typeparamref name="TDevice"/>.
/// </summary>
/// <typeparam name="TDevice">The type of device that the event targets.</typeparam>
/// <remarks>
/// External code cannot implement this interface; the system defines the events supported by each device type.
/// </remarks>
public interface IDeviceEvent<TDevice> where TDevice : InputDevice
{
    internal Event GetData(TDevice device, ulong timestamp);
}
