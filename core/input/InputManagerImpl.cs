using Godot;

namespace Prisma.Core.Input;

internal sealed partial class InputManagerImpl : Node, IInputManager
{
    private readonly Keyboard _keyboard = new();
    private readonly Mouse _mouse = new();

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
            case InputEventKey key:
                {
                    if (!_keyboard.IsEnabled || key.Echo)
                    {
                        break;
                    }

                    if (key.Pressed ? _keyboard.Press(key.PhysicalKeycode) : _keyboard.Release(key.PhysicalKeycode))
                    {

                    }
                }
                break;
            case InputEventMouseButton button:
                {
                    if (!_mouse.IsEnabled)
                    {
                        return;
                    }

                    bool changed;

                    if (Mouse.IsButtonWheel(button.ButtonIndex))
                    {
                        changed = _mouse.AddScroll(button.ButtonIndex, button.Factor);
                    }
                    else
                    {
                        changed = button.Pressed ? _mouse.Press(button.ButtonIndex) : _mouse.Release(button.ButtonIndex);
                    }

                    if (changed)
                    {

                    }
                }
                break;
            case InputEventMouseMotion motion:
                {
                    if (!_mouse.IsEnabled)
                    {
                        return;
                    }

                    if (_mouse.Move(motion.Position, motion.Relative, motion.ScreenRelative))
                    {

                    }
                }
                break;
        }
    }

    public override void _Process(double delta)
    {
        _mouse.State.SnapshotAccumulators();
    }
}
