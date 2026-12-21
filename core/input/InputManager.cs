using Godot;
using System;
using System.Collections.Generic;

namespace Prisma.Core.Input;

/// <summary>
/// Represents the input system itself: manages device connections, state updates and input users.
/// </summary>
public sealed class InputManager : IDisposable
{
    /// <summary>
    /// Device ID for an invalid device. The system never assigns this ID to any instance.
    /// </summary>
    public const int InvalidDeviceId = -1;

    private static int s_currentDeviceId = InvalidDeviceId;

    private readonly SceneTree _tree;
    private readonly List<InputDevice> _devices = [];
    private readonly Keyboard _keyboard;

    /// <summary>
    /// Creates a new <see cref="InputManager"/> that listens to the input of the specified <see cref="SceneTree"/>.
    /// </summary>
    /// <param name="tree"></param>
    public InputManager(SceneTree tree)
    {
        _tree = tree;
    }

    /// <summary>
    /// Gets a collection of the <see cref="InputDevice"/> objects currently connected.
    /// </summary>
    public IReadOnlyList<InputDevice> Devices => _devices;

    /// <summary>
    /// Stop listening for input from the attached <see cref="SceneTree"/>.
    /// </summary>
    public void Dispose()
    {
    }
}
