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

    private InputSystem? _input;

    /// <summary>
    /// Gets access to the input system interface.
    /// </summary>
    /// <exception cref="InvalidOperationException">The autoload is not in the scene tree.</exception>
    public static InputSystem Input => GetInstance()._input!;

    /// <inheritdoc/>
    public override void _EnterTree()
    {
        if (s_instance is not null)
        {
            QueueFree();
            return;
        }

        _input = new InputSystem(GetTree(), InputUpdateMode.UpdateInProcess);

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

        s_instance = null;
    }

    private static Game GetInstance()
    {
        if (s_instance is null)
        {
            throw new InvalidOperationException("Cannot access the Game autoload because it is not in the scene tree.");
        }

        return s_instance;
    }
}
