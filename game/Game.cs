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

    [Export]
    private InputManagerImpl? _input;

    /// <summary>
    /// Gets access to the input system interface.
    /// </summary>
    /// <exception cref="InvalidOperationException">Thrown if the game is not running.</exception>
    public static IInputManager Input => GetInstance()._input!;

    private static Game GetInstance()
    {
        if (s_instance is null)
        {
            throw new InvalidOperationException("Cannot access the game systems while the game is not running.");
        }

        return s_instance;
    }

    // The class is instantiated through the autload mechanism of Godot.
    private Game()
    {
        if (s_instance is not null)
        {
            QueueFree();
            return;
        }

        s_instance = this;
    }

    /// <inheritdoc/>
    public override void _Ready()
    {
        if (_input is null)
        {
            throw new InvalidOperationException("The input system is not initialized.");
        }
    }
}
