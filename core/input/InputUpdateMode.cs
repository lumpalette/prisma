namespace Prisma.Core.Input;

/// <summary>
/// Specifies the update modes for the input system.
/// </summary>
public enum InputUpdateMode
{
    /// <summary>
    /// The system updates automatically before every <c>_process</c> callback.
    /// </summary>
    UpdateInProcess,

    /// <summary>
    /// The system updates automatically before every <c>_physics_process</c> callback.
    /// </summary>
    UpdateInPhysics,

    /// <summary>
    /// The system does not update automatically. This requires calling <see cref="InputSystem.Update"/> manually.
    /// </summary>
    UpdateManually,
}
