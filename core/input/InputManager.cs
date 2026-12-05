using Godot;

namespace Prisma.Core.Input;

public sealed partial class InputManager
{
    private readonly Keyboard _keyboard = new();
    private readonly Mouse _mouse = new();

    public void RouteEvent(InputEvent @event)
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

    public void Update()
    {
        _mouse.State.SnapshotAccumulators();
    }

    public void ResetDevices()
    {
        _keyboard.Reset();
        _mouse.Reset();
    }
}
