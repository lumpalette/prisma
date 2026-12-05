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
    public override void _EnterTree()
    {
        _input.EnterTree(GetTree());
    }

    /// <inheritdoc/>
    public override void _ExitTree()
    {
        _input.ExitTree(GetTree());
    }

    /// <inheritdoc/>
    public override void _Ready()
    {
        if (s_instance is null)
        {
            s_instance = this;
        }
        else
        {
            QueueFree();
        }
    }
}
