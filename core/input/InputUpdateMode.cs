namespace Prisma.Core.Input;

/// <summary>
/// Specifies the update modes for the input system.
/// </summary>
public enum InputUpdateMode
{
    /// <summary>
    /// The system updates automatically before every <c>_process</c> callback.
    /// </summary>
    Process,

    /// <summary>
    /// The system updates automatically before every <c>_physics_process</c> callback.
    /// </summary>
    Physics,

    /// <summary>
    /// The system does not update automatically. This requires calling <see cref="InputSystem.Update"/> manually.
    /// </summary>
    Manual,
}
