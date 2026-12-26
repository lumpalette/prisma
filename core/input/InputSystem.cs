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
    private const int VirtualDeviceNativeId = -1;

    private readonly SceneTree _tree;
    private readonly List<InputDevice> _devices = [];
    private readonly Queue<Event> _eventQueue = [];

    private int _currentDeviceId = InvalidDeviceId;
    private bool _disposed;

    /// <summary>
    /// Instantiates a new <see cref="InputSystem"/> that listens for input of the specified <see cref="SceneTree"/>.
    /// </summary>
    /// <param name="tree">The scene tree that receives user input.</param>
    /// <param name="updateMode">Initial update mode configuration for the system.</param>
    /// <exception cref="ArgumentNullException"><paramref name="tree"/> is <see langword="null"/>.</exception>
    public InputSystem(SceneTree tree, InputUpdateMode updateMode)
    {
        ArgumentNullException.ThrowIfNull(tree);

        _tree = tree;

        tree.Root.WindowInput += EnqueueWindowInput;
        tree.Root.FocusExited += EnqueueReleaseForNatives;

        if (UpdateMode != updateMode)
        {
            UpdateMode = updateMode;
        }
        else
        {
            SetUpdateConnection(connected: true);
        }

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
    /// Gets or sets the update mode in which the system is currently running.
    /// </summary>
    /// <exception cref="ObjectDisposedException">The property is set after the system has been disposed.</exception>
    public InputUpdateMode UpdateMode
    {
        get;
        set
        {
            ObjectDisposedException.ThrowIf(_disposed, this);

            if (field == value)
            {
                return;
            }

            SetUpdateConnection(connected: false);

            field = value;

            SetUpdateConnection(connected: true);
        }
    }

    /// <summary>
    /// Gets the keyboard currently connected to the computer.
    /// </summary>
    /// <remarks>
    /// Due to engine limitations, the system cannot check if a physical keyboard is actually connected. It assumes one
    /// is always available and this always return a valid instance.
    /// </remarks>
    public Keyboard Keyboard { get; }

    /// <summary>
    /// Updates the state of the system by processing the input events currently in the event queue.
    /// </summary>
    /// <exception cref="InvalidOperationException">
    /// <see cref="UpdateMode"/> is not set to <see cref="InputUpdateMode.UpdateManually"/>.
    /// </exception>
    /// <exception cref="ObjectDisposedException">The method is called after the system has been disposed.</exception>
    /// <remarks>
    /// This is used to update the system manually. Do not call this method unless the <see cref="UpdateMode"/> is set
    /// to <see cref="InputUpdateMode.UpdateManually"/>; otherwise, an exception will be thrown.
    /// </remarks>
    public void Update()
    {
        ObjectDisposedException.ThrowIf(_disposed, this);

        if (UpdateMode != InputUpdateMode.UpdateManually)
        {
            throw new InvalidOperationException("Cannot update the system manually unless the UpdateMode is set to UpdateManually.");
        }

        ProcessEventQueue();
    }

    /// <summary>
    /// Instantiates a new virtual <typeparamref name="TDevice"/> and adds it to the system.
    /// </summary>
    /// <typeparam name="TDevice">The type of <see cref="InputDevice"/> to add.</typeparam>
    /// <returns>The newly added <typeparamref name="TDevice"/> instance.</returns>
    /// <exception cref="ObjectDisposedException">The method is called after the system has been disposed.</exception>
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
        ObjectDisposedException.ThrowIf(_disposed, this);
        return AddVirtualDevice<TDevice>($"Virtual {typeof(TDevice).Name}");
    }

    /// <summary>
    /// Instantiates a new virtual <typeparamref name="TDevice"/> with the specified name and adds it to the system.
    /// </summary>
    /// <param name="deviceName">The name for the new device.</param>
    /// <exception cref="ArgumentNullException"><paramref name="deviceName"/> is <see langword="null"/>.</exception>
    /// <exception cref="ObjectDisposedException">The method is called after the system has been disposed.</exception>
    /// <remarks>
    /// The device remains added until it is explicitly removed with <see cref="RemoveVirtualDevice(InputDevice)"/>.
    /// </remarks>
    /// <inheritdoc cref="AddVirtualDevice{TDevice}()" path="/typeparam"/>
    /// <inheritdoc cref="AddVirtualDevice{TDevice}()" path="/returns"/>
    public TDevice AddVirtualDevice<TDevice>(string deviceName)
        where TDevice : InputDevice, IVirtualizableDevice<TDevice>
    {
        ArgumentNullException.ThrowIfNull(deviceName);
        ObjectDisposedException.ThrowIf(_disposed, this);

        return AddDevice(TDevice.Instantiate(NextDeviceId(), VirtualDeviceNativeId, deviceName));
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
    /// <exception cref="ObjectDisposedException">The method is called after the system has been disposed.</exception>
    /// <remarks>
    /// The device state is immediately reset after the device is removed.
    /// </remarks>
    public bool RemoveVirtualDevice(InputDevice device)
    {
        ArgumentNullException.ThrowIfNull(device);
        ObjectDisposedException.ThrowIf(_disposed, this);

        if (device.IsNative)
        {
            throw new ArgumentException("Cannot remove a native device.");
        }

        return RemoveDevice(device);
    }

    /// <summary>
    /// Gets the <see cref="InputDevice"/> with the specified ID.
    /// </summary>
    /// <param name="id">The ID of the device to get.</param>
    /// <returns>The matching <see cref="InputDevice"/>, if found; otherwise, <see langword="null"/>.</returns>
    /// <exception cref="ObjectDisposedException">The method is called after the system has been disposed.</exception>
    public InputDevice? GetDeviceFromId(int id)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);

        if (id > InvalidDeviceId)
        {
            foreach (var device in _devices)
            {
                if (device.Id == id)
                {
                    return device;
                }
            }
        }

        return null;
    }

    /// <summary>
    /// Gets the native <see cref="InputDevice"/> with the specified native ID.
    /// </summary>
    /// <param name="nativeId">The native ID of the device to get.</param>
    /// <returns>The matching <see cref="InputDevice"/>, if found; otherwise, <see langword="null"/>.</returns>
    /// <exception cref="ObjectDisposedException">The method is called after the system has been disposed.</exception>
    /// <remarks>
    /// This never returns virtual devices; if <paramref name="nativeId"/> is negative, a <see langword="null"/> value
    /// is returned.
    /// </remarks>
    public InputDevice? GetDeviceFromNativeId(int nativeId)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);

        if (nativeId >= 0)
        {
            foreach (var device in _devices)
            {
                if (device.NativeId == nativeId)
                {
                    return device;
                }
            }
        }

        return null;
    }

    /// <summary>
    /// Stop listening for input from the attached <see cref="SceneTree"/>.
    /// </summary>
    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        _tree.Root.WindowInput -= EnqueueWindowInput;
        _tree.Root.FocusExited -= EnqueueReleaseForNatives;

        SetUpdateConnection(connected: false);

        _disposed = true;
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
            device.State.ResetAll();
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
        switch (@event)
        {
            // --- Keyboard ---
            case InputEventKey key:
                _eventQueue.Enqueue(new Event
                {
                    Type = EventType.Digital,
                    Device = Keyboard,
                    Timestamp = Time.GetTicksUsec(),
                    ControlIndex = (int)KeyCodeConverter.ToCode(key.PhysicalKeycode, key.Location),
                    Data1 = key.Pressed ? 1.0F : 0.0F
                });
                break;
        }
    }

    private void ProcessEventQueue()
    {
        while (_eventQueue.TryDequeue(out var e))
        {
            if (!e.Device.IsEnabled)
            {
                continue;
            }

            if (e.Type != EventType.Release)
            {
                e.Device.HandleEvent(e);
            }
            else
            {
                e.Device.State.Release();
            }
        }

        foreach (var device in _devices)
        {
            device.State.Snapshot();
        }
    }

    private void SetUpdateConnection(bool connected)
    {
        switch (UpdateMode)
        {
            case InputUpdateMode.UpdateInProcess:
                if (connected)
                {
                    _tree.ProcessFrame += ProcessEventQueue;
                }
                else
                {
                    _tree.ProcessFrame -= ProcessEventQueue;
                }
                break;
            case InputUpdateMode.UpdateInPhysics:
                if (connected)
                {
                    _tree.PhysicsFrame += ProcessEventQueue;
                }
                else
                {
                    _tree.PhysicsFrame -= ProcessEventQueue;
                }
                break;
        }
    }

    private void EnqueueReleaseForNatives()
    {
        foreach (var device in _devices)
        {
            if (device.IsNative)
            {
                _eventQueue.Enqueue(new Event
                {
                    Type = EventType.Release,
                    Device = device,
                    Timestamp = Time.GetTicksUsec()
                });
            }
        }
    }
}
