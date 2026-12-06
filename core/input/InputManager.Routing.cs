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

        if (!Keyboard.IsMappable(key.PhysicalKeycode))
        {
#if DEBUG
            GD.PushWarning($"InputManager: Received unknown keyboard key ({key.PhysicalKeycode}).");
#endif
            return;
        }

        var changed = key.Pressed ? Keyboard.Press(key.PhysicalKeycode) : Keyboard.Release(key.PhysicalKeycode);
    }

    private void RouteMouseButtonEvent(InputEventMouseButton button)
    {
        if (!Mouse.IsEnabled)
        {
            return;
        }

        bool changed;

        if (Mouse.IsButtonWheel(button.ButtonIndex))
        {
            // Every wheel scroll produces a press and release event, so we ignore the second one.
            if (!button.Pressed)
            {
                return;
            }

            var factor = (button.Factor > 0.0F) ? button.Factor : 1.0F;
            var direction = Mouse.GetWheelDirection(button.ButtonIndex);

            changed = Mouse.AddScroll(direction * factor);
        }
        else if (Mouse.IsButtonValid(button.ButtonIndex))
        {
            changed = button.Pressed ? Mouse.PressButton(button.ButtonIndex) : Mouse.ReleaseButton(button.ButtonIndex);
        }
        else
        {
            // Something went very wrong, but we can probably ignore it? :P
#if DEBUG
            GD.PushWarning($"InputManager: Received unknown mouse button ({button.ButtonIndex}).");
#endif
            return;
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
