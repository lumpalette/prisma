using Godot;

namespace Prisma.Core.Input;

internal sealed partial class InputManagerImpl : Node, IInputManager
{
    private readonly Keyboard _keyboard;

    public override void _Ready()
    {
        ProcessMode = ProcessModeEnum.Always;
        ProcessPriority = int.MinValue;
    }

    public override void _Input(InputEvent @event)
    {
        // Only keyboards, mouses and joypads are supported; anything else is ignored.
        switch (@event)
        {
            // Keyboard.
            case InputEventKey key:
                if (!_keyboard.IsEnabled || key.Echo)
                {
                    break;
                }

                if (key.Pressed)
                {
                    _keyboard.Press(key.PhysicalKeycode);
                }
                else
                {
                    _keyboard.Release(key.PhysicalKeycode);
                }
                break;

            // Mouse.
            case InputEventMouseButton mbutton:
                break;

            case InputEventMouseMotion mmotion:
                break;

            // Joypad.
            case InputEventJoypadButton jbutton:
                break;

            case InputEventJoypadMotion jmotion:
                break;
        }
    }
}
