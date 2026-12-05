using Godot;
using System;

namespace Prisma.Core.Input;

public sealed partial class InputManager
{
    private readonly Keyboard _keyboard = new();
    private readonly Mouse _mouse = new();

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
    }

    private void RouteEvent(InputEvent @event)
    {
        // The system only supports keyboards, mouses and joypads.
        switch (@event)
        {
            case InputEventKey key:
                RouteKeyEvent(key);
                break;
            case InputEventMouseButton button:
                RouteMouseButtonEvent(button);
                break;
            case InputEventMouseMotion motion:
                RouteMouseMotionEvent(motion);
                break;
        }
    }

    private void Update()
    {
        _mouse.State.SnapshotAccumulators();
    }

    private void ResetDevices()
    {
        _keyboard.Reset();
        _mouse.Reset();
    }
}
