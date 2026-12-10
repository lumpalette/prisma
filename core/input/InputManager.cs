using Godot;
using System;

namespace Prisma.Core.Input;

public sealed class InputManager
{
    private SceneTree? _tree;

    public void Attach(SceneTree tree)
    {
        if (_tree is not null)
        {
            throw new InvalidOperationException("The input manager is already attached to a SceneTree.");
        }

        tree.ProcessFrame += Update;
        tree.Root.WindowInput += RouteEvent;
        tree.Root.FocusExited += ResetDevices;

        _tree = tree;

        GD.Print("[Input] - The input manager has started listening to the SceneTree.");
    }

    public void Detach()
    {
        if (_tree is null)
        {
            return;
        }

        _tree.ProcessFrame -= Update;
        _tree.Root.WindowInput -= RouteEvent;
        _tree.Root.FocusExited -= ResetDevices;

        _tree = null;

        GD.Print("[Input] - The input manager has stopped listening to the SceneTree.");
    }

    private void RouteEvent(InputEvent @event)
    {
    }

    private void Update()
    {
    }

    private void ResetDevices()
    {
    }
}
