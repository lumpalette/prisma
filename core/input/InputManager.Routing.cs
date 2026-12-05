using Godot;

namespace Prisma.Core.Input;

public partial class InputManager
{
    private void RouteKeyEvent(InputEventKey key)
    {
        if (!Keyboard.IsEnabled || key.Echo)
        {
            return;
        }

        if (key.Pressed ? Keyboard.Press(key.PhysicalKeycode) : Keyboard.Release(key.PhysicalKeycode))
        {

        }
    }

    private void RouteMouseButtonEvent(InputEventMouseButton button)
    {
        if (!Mouse.IsEnabled)
        {
            return;
        }

        bool changed;

        if (Input.Mouse.IsButtonWheel(button.ButtonIndex))
        {
            changed = button.Pressed && Mouse.AddScroll(button.ButtonIndex, button.Factor);
        }
        else
        {
            changed = button.Pressed ? Mouse.PressButton(button.ButtonIndex) : Mouse.ReleaseButton(button.ButtonIndex);
        }
    }

    private void RouteMouseMotionEvent(InputEventMouseMotion motion)
    {
        if (!Mouse.IsEnabled)
        {
            return;
        }

        if (Mouse.Move(motion.Position, motion.Relative, motion.ScreenRelative))
        {

        }
    }
}
