namespace Prisma;

/// <summary>
/// Contains constants representing the name of the actions used through the game.
/// </summary>
public static class GameAction
{
    /// <summary>
    /// Name for the <c>"Accept"</c> action; used to jump in battle, advance through dialogue, select options, etc.
    /// </summary>
    public const string Accept = nameof(Accept);

    /// <summary>
    /// Name for the <c>"Cancel"</c> action; used to move faster or slower, go back in menus, decline options, etc.
    /// </summary>
    public const string Cancel = nameof(Cancel);

    /// <summary>
    /// Name for the <c>"Menu"</c> action; primarily used to open or close the field menu, though its function depends
    /// on the current in-game context.
    /// </summary>
    public const string Menu = nameof(Menu);

    /// <summary>
    /// Name for the <c>"Up"</c> directional action; used for movement and menu navigation.
    /// </summary>
    public const string Up = nameof(Up);

    /// <summary>
    /// Name for the <c>"Left"</c> directional action; used for movement and menu navigation.
    /// </summary>
    public const string Left = nameof(Left);

    /// <summary>
    /// Name for the <c>"Down"</c> directional action; used for movement and menu navigation.
    /// </summary>
    public const string Down = nameof(Down);

    /// <summary>
    /// Name for the <c>"Right"</c> directional action; used for movement and menu navigation.
    /// </summary>
    public const string Right = nameof(Right);
}
