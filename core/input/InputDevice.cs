using System;
using System.Collections.Generic;

namespace Prisma.Core.Input;

/// <summary>
/// Serves as the base class for input devices supported by the input system.
/// </summary>
/// <remarks>
/// <para>
/// Devices define a set of <see cref="InputControl"/> objects to model a standardized hardware type, such as keyboards
/// or gamepads, and provide an API to access them.
/// </para>
/// <para>
/// Instances are not reused across connections: if hardware is disconnected and later reconnected, it is treated as a
/// new device with a new <see cref="Id"/> assigned.
/// </para>
/// <para>
/// The state of a device is driven by the system's event queue. <b>Native devices</b> represent hardware reported by
/// the engine, which automatically queues events for them. On the other hand, <b>Virtual devices</b> are entirely
/// software-simulated, meaning their state is driven by events queued via code.
/// </para>
/// <para>
/// External code cannot extend this class; the system supports a fixed set of device types determined by the engine.
/// </para>
/// </remarks>
public closed class InputDevice
{
    private readonly List<InputControl> _controls = [];
    private readonly Dictionary<string, InputControl> _controlsByName = [with(StringComparer.OrdinalIgnoreCase)];

    private protected InputDevice(
        int id,
        int nativeId,
        string name,
        int digitals = 0,
        int analogs = 0,
        int accumulators = 0)
    {
        Id = id;
        NativeId = nativeId;
        Name = name;
        State = new DeviceState(digitals, analogs, accumulators);
    }

    /// <summary>
    /// Gets the unique ID assigned to the device by the system.
    /// </summary>
    /// <remarks>
    /// The device receives a fixed ID when it is added to the system, ensuring it is never reused.
    /// </remarks>
    public int Id { get; }

    /// <summary>
    /// Gets the ID assigned to the device by the engine.
    /// </summary>
    /// <remarks>
    /// <para>
    /// The engine may reuse the same ID for different devices: when a device is removed, its ID may be assigned to a
    /// new device.
    /// </para>
    /// <para>
    /// This ID is valid only for native devices; for virtual devices, it returns a negative value.
    /// </para>
    /// </remarks>
    public int NativeId { get; }

    /// <summary>
    /// Gets a value indicating whether the device was reported by the engine.
    /// </summary>
    /// <value><see langword="true"/> if the device is native; <see langword="false"/> if it is virtual.</value>
    public bool IsNative => NativeId >= 0;

    /// <summary>
    /// Gets the human-readable name of the device.
    /// </summary>
    /// <remarks>
    /// For native devices, this is the product name reported by the engine, if available; for virtual devices, this is
    /// the name specified when the device was created. Note that this name is not unique, as devices of the same model
    /// share the same name.
    /// </remarks>
    public string Name { get; }

    /// <summary>
    /// Gets or sets a value indicating whether the device can receive input events from the system. The default value
    /// is <see langword="true"/>.
    /// </summary>
    /// <remarks>
    /// Setting this property to <see langword="false"/> on an enabled device automatically resets its state.
    /// </remarks>
    public bool IsEnabled
    {
        get;
        set
        {
            if (field && !value)
            {
                State.Reset();
            }

            field = value;
        }
    } = true;

    /// <summary>
    /// Gets a value indicating whether the device is currently added to the system.
    /// </summary>
    /// <remarks>
    /// This property is set to <see langword="false"/> when the device is removed or the the system is disposed.
    /// Removed devices cannot be added again.
    /// </remarks>
    public bool IsAdded => Owner is not null;

    /// <summary>
    /// Gets a collection of the <see cref="InputControl"/> objects that make up the device.
    /// </summary>
    public IReadOnlyList<InputControl> Controls => _controls;

    /// <summary>
    /// Gets the <see cref="InputControl"/> on the device with the specified name.
    /// </summary>
    /// <param name="name">The name of the control to access, case-insensitive.</param>
    /// <returns>The <see cref="InputControl"/> with the specified name.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="name"/> is <see langword="null"/>.</exception>
    /// <exception cref="KeyNotFoundException">
    /// A control with the specified <paramref name="name"/> does not exist on the device.
    /// </exception>
    public InputControl this[string name]
    {
        get
        {
            ArgumentNullException.ThrowIfNull(name);

            if (!_controlsByName.TryGetValue(name, out var control))
            {
                throw new KeyNotFoundException($"Device '{Name}' (ID: {Id}) does not have a control named '{name}'.");
            }

            return control;
        }
    }

    // This is internal instead of private protected because controls need to access it.
    internal DeviceState State { get; }

    // Used to differentiate between input systems in case more than one is created for some reason.
    internal InputSystem? Owner { get; set; }

    // Changes the state of the device depending on the received data.
    internal abstract void HandleEvent(in Event e);

    // Every control defined by the device must be registered, even synthetic ones.
    private protected TControl AddControl<TControl>(TControl control) where TControl : InputControl
    {
        _controlsByName.Add(control.Name, control);
        _controls.Add(control);

        return control;
    }
}
