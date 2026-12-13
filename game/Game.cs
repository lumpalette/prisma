using Godot;
using Prisma.Core.Input;
using System;

namespace Prisma;

/// <summary>
/// Represents the core of the game, providing global access to the main systems.
/// </summary>
public sealed partial class Game : Node
{
    private static Game? s_instance;

    private InputManager? _input;

    /// <summary>
    /// Gets access to the input system interface.
    /// </summary>
    /// <exception cref="InvalidOperationException">
    /// The <see cref="Game"/> autoload is not in the scene tree.
    /// </exception>
    public static InputManager Input => GetInstance()._input!;

    /// <inheritdoc/>
    public override void _EnterTree()
    {
        if (s_instance is not null)
        {
            QueueFree();
            return;
        }

        _input = new InputManager(GetTree());

        s_instance = this;
    }

    /// <inheritdoc/>
    public override void _ExitTree()
    {
        if (s_instance != this)
        {
            return;
        }

        _input?.Dispose();
        _input = null;

        s_instance = null;
    }

    private static Game GetInstance()
    {
        if (s_instance is null)
        {
            throw new InvalidOperationException("The game systems cannot be accessed because the Game autoload has not been initialized.");
        }

        return s_instance;
    }
}
