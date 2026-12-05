using Godot;

namespace Prisma.Core.Input;

public partial class InputManager
{
    private void RouteKeyEvent(InputEventKey key)
    {
        if (!_keyboard.IsEnabled || key.Echo)
        {
            return;
        }

        if (key.Pressed ? _keyboard.Press(key.PhysicalKeycode) : _keyboard.Release(key.PhysicalKeycode))
        {

        }
    }

    private void RouteMouseButtonEvent(InputEventMouseButton button)
    {
        if (!_mouse.IsEnabled)
        {
            return;
        }

        bool changed;

        if (Mouse.IsButtonWheel(button.ButtonIndex))
        {
            changed = button.Pressed && _mouse.AddScroll(button.ButtonIndex, button.Factor);
        }
        else
        {
            changed = button.Pressed ? _mouse.Press(button.ButtonIndex) : _mouse.Release(button.ButtonIndex);
        }
    }

    private void RouteMouseMotionEvent(InputEventMouseMotion motion)
    {
        if (!_mouse.IsEnabled)
        {
            return;
        }

        if (_mouse.Move(motion.Position, motion.Relative, motion.ScreenRelative))
        {

        }
    }
}
