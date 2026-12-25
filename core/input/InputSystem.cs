using Godot;
using System;
using System.Collections.Generic;

namespace Prisma.Core.Input;

/// <summary>
/// Represents the input system itself: manages device connections, state updates and input users.
/// </summary>
public sealed class InputSystem : IDisposable
{
    /// <summary>
    /// Device ID for an invalid device. The system never assigns this ID to any instance.
    /// </summary>
    public const int InvalidDeviceId = -1;

    // Native ID shared by all virtual devices. The value itself does not matter; it only matters that is it negative.
    internal const int VirtualDeviceNativeId = -1;

    private readonly SceneTree _tree;
    private readonly List<InputDevice> _devices = [];
    private int _currentDeviceId = InvalidDeviceId;

    /// <summary>
    /// Instantiates a new <see cref="InputSystem"/> that listens for input of the specified <see cref="SceneTree"/>.
    /// </summary>
    /// <param name="tree">The scene tree that receives user input.</param>
    public InputSystem(SceneTree tree)
    {
        _tree = tree;

        tree.Root.WindowInput += EnqueueWindowInput;

        Keyboard = AddDevice(new Keyboard(NextDeviceId(), (int)InputEvent.DeviceIdKeyboard, "Keyboard"));
    }

    /// <summary>
    /// Occurs when a new <see cref="InputDevice"/> is added to the system.
    /// </summary>
    public event Action<InputDevice>? DeviceAdded;

    /// <summary>
    /// Occurs when an <see cref="InputDevice"/> is removed from the system.
    /// </summary>
    public event Action<InputDevice>? DeviceRemoved;

    /// <summary>
    /// Gets a collection of the <see cref="InputDevice"/> objects currently added to the system.
    /// </summary>
    public IReadOnlyList<InputDevice> Devices => _devices;

    /// <summary>
    /// Gets the keyboard currently connected to the computer.
    /// </summary>
    /// <remarks>
    /// Due to engine limitations, the system cannot check if a physical keyboard is actually connected. It assumes one
    /// is always available and this always return a valid instance.
    /// </remarks>
    public Keyboard Keyboard { get; }

    /// <summary>
    /// Stop listening for input from the attached <see cref="SceneTree"/>.
    /// </summary>
    public void Dispose()
    {
    }

    /// <summary>
    /// Instantiates a new virtual <typeparamref name="TDevice"/> and adds it to the system.
    /// </summary>
    /// <typeparam name="TDevice">The type of <see cref="InputDevice"/> to add.</typeparam>
    /// <returns>The newly added <typeparamref name="TDevice"/> instance.</returns>
    /// <remarks>
    /// <para>
    /// The device is assigned a default name in the format "Virtual <c>{Name}</c>", where <c>{Name}</c> is the name of
    /// <typeparamref name="TDevice"/>.
    /// </para>
    /// <para>
    /// The device remains in the system until it is explicitly removed with
    /// <see cref="RemoveVirtualDevice(InputDevice)"/>.
    /// </para>
    /// </remarks>
    public TDevice AddVirtualDevice<TDevice>()
        where TDevice : InputDevice, IVirtualizableDevice<TDevice>
    {
        return AddVirtualDevice<TDevice>($"Virtual {typeof(TDevice).Name}");
    }

    /// <summary>
    /// Instantiates a new virtual <typeparamref name="TDevice"/> with the specified name and adds it to the system.
    /// </summary>
    /// <param name="deviceName">The name for the new device.</param>
    /// <exception cref="ArgumentNullException"><paramref name="deviceName"/> is <see langword="null"/>.</exception>
    /// <remarks>
    /// The device remains in the system until it is explicitly removed with
    /// <see cref="RemoveVirtualDevice(InputDevice)"/>.
    /// </remarks>
    /// <inheritdoc cref="AddVirtualDevice{TDevice}()" path="/typeparam"/>
    /// <inheritdoc cref="AddVirtualDevice{TDevice}()" path="/returns"/>
    public TDevice AddVirtualDevice<TDevice>(string deviceName)
        where TDevice : InputDevice, IVirtualizableDevice<TDevice>
    {
        ArgumentNullException.ThrowIfNull(deviceName);
        return AddDevice(TDevice.Instantiate(NextDeviceId(), deviceName));
    }

    /// <summary>
    /// Removes a previously added virtual device from the system.
    /// </summary>
    /// <param name="device">The virtual device to remove.</param>
    /// <returns>
    /// <see langword="true"/> if the device was removed; <see langword="false"/> if it had already been removed.
    /// </returns>
    /// <exception cref="ArgumentException"><paramref name="device"/> is native.</exception>
    /// <exception cref="ArgumentNullException"><paramref name="device"/> is <see langword="null"/>.</exception>
    /// <remarks>
    /// The device state is immediately reset after the device is removed.
    /// </remarks>
    public bool RemoveVirtualDevice(InputDevice device)
    {
        ArgumentNullException.ThrowIfNull(device);

        if (device.IsNative)
        {
            throw new ArgumentException("Cannot remove a native device.");
        }

        return RemoveDevice(device);
    }

    private TDevice AddDevice<TDevice>(TDevice device) where TDevice : InputDevice
    {
        if (!_devices.Contains(device))
        {
            _devices.Add(device);
            DeviceAdded?.Invoke(device);
        }

        return device;
    }

    private bool RemoveDevice(InputDevice device)
    {
        bool removed = _devices.Remove(device);

        if (removed)
        {
            device.Reset();
            DeviceRemoved?.Invoke(device);
        }

        return removed;
    }

    private int NextDeviceId()
    {
        return ++_currentDeviceId;
    }

    private void EnqueueWindowInput(InputEvent @event)
    {
    }
}
