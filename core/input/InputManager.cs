using Godot;
using System;

namespace Prisma.Core.Input;

public sealed class InputManager : IDisposable
{
    private readonly SceneTree _tree;

    public InputManager(SceneTree tree)
    {
        _tree = tree;
    }

    public void Dispose()
    {
    }
}
