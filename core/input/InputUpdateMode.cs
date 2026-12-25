namespace Prisma.Core.Input;

/// <summary>
/// Specifies the update modes for the input system.
/// </summary>
public enum InputUpdateMode
{
    /// <summary>
    /// The system is automatically updated before every <c>_process</c> callback.
    /// </summary>
    UpdateInProcess,

    /// <summary>
    /// The system is automatically updated before every <c>_physics_process</c> callback.
    /// </summary>
    UpdateInPhysics,

    /// <summary>
    /// The system do not update automatically. In this mode, <see cref="InputSystem.Update"/> must be called manually.
    /// </summary>
    UpdateManually,
}
