using System.Threading;

namespace Prisma.Core.Input;

/// <summary>
/// Serves as the base class for all types of input devices.
/// </summary>
public abstract class InputDevice
{
    private static int s_nextId;

    // Called from concrete device types.
    internal InputDevice(int digitalCount, int analogCount, int accumulatorCount)
    {
        // qué tal si mejor borro todo y ya alv mmmm
        Id = Interlocked.Increment(ref s_nextId);
        State = new DeviceState(digitalCount, analogCount, accumulatorCount);
    }

    /// <summary>
    /// Gets the persistent, globally unique numerical identifier assigned to the device.
    /// </summary>
    public int Id { get; }

    /// <summary>
    /// Gets a value indicating whether the device is automatically updated by upcoming input events from the users.
    /// </summary>
    public bool IsEnabled
    {
        get;
        set
        {
            if (field == value)
            {
                return;
            }

            field = value;
            Reset();
        }
    } = true;

    // Holds the current state of the device, directly modified by the device itself and the input manager.
    internal DeviceState State { get; }

    /// <summary>
    /// Resets the state of the device.
    /// </summary>
    public virtual void Reset() => State.Reset();
}
