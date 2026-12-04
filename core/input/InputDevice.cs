using System.Threading;

namespace Prisma.Core.Input;

/// <summary>
/// Serves as the base class for all types of input devices.
/// </summary>
public abstract class InputDevice
{
    private static int s_nextId;

    /// <summary>
    /// Creates a new <see cref="InputDevice"/> object with a unique device ID assigned.
    /// </summary>
    protected InputDevice()
    {
        Id = Interlocked.Increment(ref s_nextId); // qué tal si mejor borro todo y ya alv.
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

    /// <summary>
    /// Resets the state of the device.
    /// </summary>
    public abstract void Reset();
}
