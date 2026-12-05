using Godot;
using Prisma.Core.Input;
using System;

namespace Prisma;

/// <summary>
/// Represents the core of the game, providing global access to the main systems.
/// </summary>
public sealed partial class Game : Node
{
    private readonly InputManager _input = new();

    private static Game? s_instance;

    /// <summary>
    /// Gets access to the input system interface.
    /// </summary>
    /// <exception cref="InvalidOperationException">
    /// Thrown if the <see cref="Game"/> autoload is not in the scene tree.
    /// </exception>
    public static InputManager Input => GetInstance()._input;

    /// <inheritdoc/>
    public override void _EnterTree()
    {
        if (s_instance is not null)
        {
            QueueFree();
            return;
        }

        _input.EnterTree(GetTree());

        s_instance = this;
    }

    /// <inheritdoc/>
    public override void _ExitTree()
    {
        if (s_instance != this)
        {
            return;
        }

        _input.ExitTree(GetTree());

        s_instance = null;
    }

    private static Game GetInstance()
    {
        if (s_instance is null)
        {
            throw new InvalidOperationException("The game systems are unavailable because the Game autoload is not in the scene tree.");
        }

        return s_instance;
    }
}
