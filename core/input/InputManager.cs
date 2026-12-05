using Godot;

namespace Prisma.Core.Input;

public sealed partial class InputManager
{
    private readonly Keyboard _keyboard = new();
    private readonly Mouse _mouse = new();

    public void EnterTree(SceneTree tree)
    {
        tree.ProcessFrame += Update;

        var root = tree.Root;
        root.WindowInput += RouteEvent;
        root.FocusExited += ResetDevices;
    }

    public void ExitTree(SceneTree tree)
    {
        tree.ProcessFrame -= Update;

        var root = tree.Root;
        root.WindowInput -= RouteEvent;
        root.FocusExited -= ResetDevices;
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
