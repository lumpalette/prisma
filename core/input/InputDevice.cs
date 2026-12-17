using System.Collections.Generic;
using System.Threading;

namespace Prisma.Core.Input;

/// <summary>
/// Represents an input device supported by the input system.
/// </summary>
/// <remarks>
/// <para>
/// An input device defines a list of <see cref="InputControl"/> objects for a specific, standardized type of hardware
/// (such as US QWERTY keyboards or SDL gamepads) and provides an interface to access them.
/// </para>
/// <para>
/// The <see cref="InputManager"/> is responsible for connecting and updating input devices. <b>Native devices</b> are
/// created automatically when the engine reports them, whereas <b>virtual devices</b> are created manually through
/// code and do not represent physical hardware.
/// </para>
/// <para>
/// The system supports a fixed set of device types; external code cannot define custom subclasses.
/// </para>
/// </remarks>
public abstract class InputDevice
{
    private const int InvalidId = 0;
    private const int InvalidNativeId = -1;

    private static int s_currentId = InvalidId;

    private readonly List<InputControl> _controls = [];

    private protected InputDevice(DeviceLayout layout, int nativeId = InvalidNativeId)
    {
        State = new DeviceState(layout);

        Id = Interlocked.Increment(ref s_currentId);
        NativeId = (nativeId >= 0) ? nativeId : InvalidNativeId;
    }

    /// <summary>
    /// Gets the unique numeric identifier assigned to the device for the current game session.
    /// </summary>
    /// <remarks>
    /// <para>
    /// This identifier is assigned by the system when the device is created and differs from the one the engine
    /// assigns to native devices; see <see cref="NativeId"/> for details.
    /// </para>
    /// <para>
    /// Values for this property are immutable, always positive, and never reused across devices.
    /// </para>
    /// </remarks>
    public int Id { get; }

    /// <summary>
    /// Gets the numeric identifier assigned by the engine to the device.
    /// </summary>
    /// <remarks>
    /// <para>
    /// The engine can reuse the same identifier for different devices: once a device is disconnected, its identifier
    /// may be assigned to a different device.
    /// </para>
    /// <para>
    /// This identifier is only valid for native devices; for virtual devices, the identifier is always negative.
    /// </para>
    /// </remarks>
    public int NativeId { get; }

    /// <summary>
    /// Gets a value indicating whether the device represents hardware reported by the engine.
    /// </summary>
    /// <value>
    /// <see langword="true"/> if the device is a native device; <see langword="false"/> if it is a virtual device.
    /// </value>
    public bool IsNative => NativeId >= 0;

    /// <summary>
    /// Gets or sets a value indicating whether the device can receive input from the <see cref="InputManager"/>.
    /// </summary>
    /// <value>
    /// <see langword="true"/> if the device is currently enabled; otherwise, <see langword="false"/>. The default is
    /// <see langword="true"/>.
    /// </value>
    public bool IsEnabled { get; set; } = true;

    // This is internal rather than protected because it needs to be accessed by the InputManager.
    internal DeviceState State { get; }

    // Simulates a release for all controls on the device.
    internal void Release()
    {
        State.Release();
        OnStateCleared();
    }

    // Resets the entire state block to 0.
    internal void Reset()
    {
        State.Reset();
        OnStateCleared();
    }

    // Registers a control to the device. All controls must be registered, even synthetic ones.
    private protected T AddControl<T>(T control) where T : InputControl
    {
        _controls.Add(control);
        return control;
    }

    // A callback for when the state of the device is reset.
    private protected virtual void OnStateCleared()
    {
    }
}
