using Godot;
using Prisma.Core.Input;
using System;

namespace Prisma;

/// <summary>
/// Represents the core of the game, providing global access to the main systems.
/// </summary>
public sealed partial class Game : Node
{
    /// <summary>
    /// Gets access to the input system interface.
    /// </summary>
    public IInputManager Input => throw new NotImplementedException();
}
