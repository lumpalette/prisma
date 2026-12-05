using Godot;
using Prisma.Core.Input;

namespace Prisma;

/// <summary>
/// Represents the core of the game, providing global access to the main systems.
/// </summary>
public sealed partial class Game : Node
{
    private readonly InputManager _input = new();

    private static Game? s_instance;

    /// <inheritdoc/>
    public override void _Ready()
    {
        if (s_instance is not null)
        {
            QueueFree();
            return;
        }

        s_instance = this;

        ProcessMode = ProcessModeEnum.Always;
        ProcessPriority = int.MinValue;
    }

    /// <inheritdoc/>
    public override void _Input(InputEvent @event) => _input.RouteEvent(@event);

    /// <inheritdoc/>
    public override void _Notification(int what)
    {
        switch ((long)what)
        {
            case NotificationApplicationFocusOut:
                _input.ResetDevices();
                break;
        }
    }

    /// <inheritdoc/>
    public override void _Process(double delta) => _input.Update();
}
