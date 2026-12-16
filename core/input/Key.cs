namespace Prisma.Core.Input;

/// <summary>
/// Specifies physical keys on a keyboard, named according to the U.S. QWERTY keyboard layout.
/// </summary>
/// <remarks>
/// <para>
/// Key positions are based on the U.S. QWERTY keyboard layout and are independent of the current keyboard layout.
/// </para>
/// <para>
/// The keys are classified into six groups:
/// <list type="number">
///     <item>
///         <term>Text</term>
///         <description>Printable character keys, including letters, digits, symbols, and space.</description>
///     </item>
///     <item>
///         <term>Editing and navigation</term>
///         <description>Keys for text deletion, confirmation, and cursor movement.</description>
///     </item>
///     <item>
///         <term>Modifiers</term>
///         <description>Keys used in combination with others to modify input behavior.</description>
///     </item>
///     <item>
///         <term>Lock and system</term>
///         <description>Keys that toggle keyboard states or invoke OS-level actions.</description>
///     </item>
///     <item>
///         <term>Numeric keypad</term>
///         <description>Dedicated number pad keys for digits and basic arithmetic.</description>
///     </item>
///     <item>
///         <term>Function</term>
///         <description>Programmable function keys (F1–F12) for system or app shortcuts.</description>
///     </item>
/// </list>
/// </para>
/// </remarks>
public enum Key // oh my god bruh🥀
{
    /// <summary>
    /// Sentinel value representing an invalid key.
    /// </summary>
    None,

    #region Group 1: Text
    /// <summary>
    /// The space bar key.
    /// </summary>
    Space,

    /// <summary>
    /// The key labeled [<c>`</c>] in the main key block.
    /// </summary>
    Backquote,

    /// <summary>
    /// The key labeled [<c>-</c>] in the main key block.
    /// </summary>
    Minus,

    /// <summary>
    /// The key labeled [<c>=</c>] in the main key block.
    /// </summary>
    Equals,

    /// <summary>
    /// The key labeled [<c>[</c>] in the main key block.
    /// </summary>
    LeftBracket,

    /// <summary>
    /// The key labeled [<c>]</c>] in the main key block.
    /// </summary>
    RightBracket,

    /// <summary>
    /// The key labeled [<c>\</c>] in the main key block.
    /// </summary>
    Backslash,

    /// <summary>
    /// The key labeled [<c>;</c>] in the main key block.
    /// </summary>
    Semicolon,

    /// <summary>
    /// The key labeled [<c>'</c>] in the main key block.
    /// </summary>
    Quote,

    /// <summary>
    /// The key labeled [<c>,</c>] in the main key block.
    /// </summary>
    Comma,

    /// <summary>
    /// The key labeled [<c>.</c>] in the main key block.
    /// </summary>
    Period,

    /// <summary>
    /// The key labeled [<c>/</c>] in the main key block.
    /// </summary>
    Slash,

    /// <summary>
    /// The key labeled [<c>A</c>] in the main key block.
    /// </summary>
    A,

    /// <summary>
    /// The key labeled [<c>B</c>] in the main key block.
    /// </summary>
    B,

    /// <summary>
    /// The key labeled [<c>C</c>] in the main key block.
    /// </summary>
    C,

    /// <summary>
    /// The key labeled [<c>D</c>] in the main key block.
    /// </summary>
    D,

    /// <summary>
    /// The key labeled [<c>E</c>] in the main key block.
    /// </summary>
    E,

    /// <summary>
    /// The key labeled [<c>F</c>] in the main key block.
    /// </summary>
    F,

    /// <summary>
    /// The key labeled [<c>G</c>] in the main key block.
    /// </summary>
    G,

    /// <summary>
    /// The key labeled [<c>H</c>] in the main key block.
    /// </summary>
    H,

    /// <summary>
    /// The key labeled [<c>I</c>] in the main key block.
    /// </summary>
    I,

    /// <summary>
    /// The key labeled [<c>J</c>] in the main key block.
    /// </summary>
    J,

    /// <summary>
    /// The key labeled [<c>K</c>] in the main key block.
    /// </summary>
    K,

    /// <summary>
    /// The key labeled [<c>L</c>] in the main key block.
    /// </summary>
    L,

    /// <summary>
    /// The key labeled [<c>M</c>] in the main key block.
    /// </summary>
    M,

    /// <summary>
    /// The key labeled [<c>N</c>] in the main key block.
    /// </summary>
    N,

    /// <summary>
    /// The key labeled [<c>O</c>] in the main key block.
    /// </summary>
    O,

    /// <summary>
    /// The key labeled [<c>P</c>] in the main key block.
    /// </summary>
    P,

    /// <summary>
    /// The key labeled [<c>Q</c>] in the main key block.
    /// </summary>
    Q,

    /// <summary>
    /// The key labeled [<c>R</c>] in the main key block.
    /// </summary>
    R,

    /// <summary>
    /// The key labeled [<c>S</c>] in the main key block.
    /// </summary>
    S,

    /// <summary>
    /// The key labeled [<c>T</c>] in the main key block.
    /// </summary>
    T,

    /// <summary>
    /// The key labeled [<c>U</c>] in the main key block.
    /// </summary>
    U,

    /// <summary>
    /// The key labeled [<c>V</c>] in the main key block.
    /// </summary>
    V,

    /// <summary>
    /// The key labeled [<c>W</c>] in the main key block.
    /// </summary>
    W,

    /// <summary>
    /// The key labeled [<c>X</c>] in the main key block.
    /// </summary>
    X,

    /// <summary>
    /// The key labeled [<c>Y</c>] in the main key block.
    /// </summary>
    Y,

    /// <summary>
    /// The key labeled [<c>Z</c>] in the main key block.
    /// </summary>
    Z,

    /// <summary>
    /// The key labeled [<c>0</c>] in the row of digit characters.
    /// </summary>
    Digit0,

    /// <summary>
    /// The key labeled [<c>1</c>] in the row of digit characters.
    /// </summary>
    Digit1,

    /// <summary>
    /// The key labeled [<c>2</c>] in the row of digit characters.
    /// </summary>
    Digit2,

    /// <summary>
    /// The key labeled [<c>3</c>] in the row of digit characters.
    /// </summary>
    Digit3,

    /// <summary>
    /// The key labeled [<c>4</c>] in the row of digit characters.
    /// </summary>
    Digit4,

    /// <summary>
    /// The key labeled [<c>5</c>] in the row of digit characters.
    /// </summary>
    Digit5,

    /// <summary>
    /// The key labeled [<c>6</c>] in the row of digit characters.
    /// </summary>
    Digit6,

    /// <summary>
    /// The key labeled [<c>7</c>] in the row of digit characters.
    /// </summary>
    Digit7,

    /// <summary>
    /// The key labeled [<c>8</c>] in the row of digit characters.
    /// </summary>
    Digit8,

    /// <summary>
    /// The key labeled [<c>9</c>] in the row of digit characters.
    /// </summary>
    Digit9,
    #endregion

    #region Group 2: Editing and navigation
    /// <summary>
    /// The main enter key.
    /// </summary>
    Enter,

    /// <summary>
    /// The tab key.
    /// </summary>
    Tab,

    /// <summary>
    /// The backspace key (labeled "delete" on Mac keyboards).
    /// </summary>
    Backspace,

    /// <summary>
    /// The escape key.
    /// </summary>
    Escape,

    /// <summary>
    /// The insert key.
    /// </summary>
    Insert,

    /// <summary>
    /// The forward delete key.
    /// </summary>
    Delete,

    /// <summary>
    /// The home key.
    /// </summary>
    Home,

    /// <summary>
    /// The end key.
    /// </summary>
    End,

    /// <summary>
    /// The page up key.
    /// </summary>
    PageUp,

    /// <summary>
    /// The page down key.
    /// </summary>
    PageDown,

    /// <summary>
    /// The up arrow key.
    /// </summary>
    Up,

    /// <summary>
    /// The down arrow key.
    /// </summary>
    Down,

    /// <summary>
    /// The left arrow key.
    /// </summary>
    Left,

    /// <summary>
    /// The right arrow key.
    /// </summary>
    Right,
    #endregion

    #region Group 3: Modifiers
    /// <summary>
    /// The shift key on the left side of the keyboard.
    /// </summary>
    LeftShift,

    /// <summary>
    /// The shift key on the right side of the keyboard.
    /// </summary>
    RightShift,

    /// <summary>
    /// The control key on the left side of the keyboard.
    /// </summary>
    LeftCtrl,

    /// <summary>
    /// The control key on the right side of the keyboard.
    /// </summary>
    RightCtrl,

    /// <summary>
    /// The system "meta" key (Windows on PC, Apple/Command on Mac, Super on Linux) on the left side of the keyboard.
    /// </summary>
    LeftMeta,

    /// <summary>
    /// The system "meta" key (Windows on PC, Apple/Command on Mac, Super on Linux) on the right side of the keyboard.
    /// </summary>
    RightMeta,

    /// <summary>
    /// The alternate key on the left side of the keyboard.
    /// </summary>
    LeftAlt,

    /// <summary>
    /// The alternate key on the right side of the keyboard.
    /// </summary>
    RightAlt,
    #endregion

    #region Group 4: Lock and system
    /// <summary>
    /// The caps lock key.
    /// </summary>
    CapsLock,

    /// <summary>
    /// The num lock key.
    /// </summary>
    NumLock,

    /// <summary>
    /// The scroll lock key.
    /// </summary>
    ScrollLock,

    /// <summary>
    /// The print screen key.
    /// </summary>
    PrintScreen,

    /// <summary>
    /// The pause key.
    /// </summary>
    Pause,

    /// <summary>
    /// The context menu key.
    /// </summary>
    Menu,
    #endregion

    #region Group 5: Numeric keypad
    /// <summary>
    /// The key labeled [<c>0</c>] on the numeric keypad.
    /// </summary>
    Numpad0,

    /// <summary>
    /// The key labeled [<c>1</c>] on the numeric keypad.
    /// </summary>
    Numpad1,

    /// <summary>
    /// The key labeled [<c>2</c>] on the numeric keypad.
    /// </summary>
    Numpad2,

    /// <summary>
    /// The key labeled [<c>3</c>] on the numeric keypad.
    /// </summary>
    Numpad3,

    /// <summary>
    /// The key labeled [<c>4</c>] on the numeric keypad.
    /// </summary>
    Numpad4,

    /// <summary>
    /// The key labeled [<c>5</c>] on the numeric keypad.
    /// </summary>
    Numpad5,

    /// <summary>
    /// The key labeled [<c>6</c>] on the numeric keypad.
    /// </summary>
    Numpad6,

    /// <summary>
    /// The key labeled [<c>7</c>] on the numeric keypad.
    /// </summary>
    Numpad7,

    /// <summary>
    /// The key labeled [<c>8</c>] on the numeric keypad.
    /// </summary>
    Numpad8,

    /// <summary>
    /// The key labeled [<c>9</c>] on the numeric keypad.
    /// </summary>
    Numpad9,

    /// <summary>
    /// The key labeled [<c>+</c>] on the numeric keypad.
    /// </summary>
    NumpadAdd,

    /// <summary>
    /// The key labeled [<c>-</c>] on the numeric keypad.
    /// </summary>
    NumpadSubtract,

    /// <summary>
    /// The key labeled [<c>*</c>] on the numeric keypad.
    /// </summary>
    NumpadMultiply,

    /// <summary>
    /// The key labeled [<c>/</c>] on the numeric keypad.
    /// </summary>
    NumpadDivide,

    /// <summary>
    /// The key labeled [<c>.</c>] on the numeric keypad.
    /// </summary>
    NumpadPeriod,

    /// <summary>
    /// The enter key on the numeric keypad.
    /// </summary>
    NumpadEnter,
    #endregion

    #region Group 6: Function
    /// <summary>
    /// The F1 function key.
    /// </summary>
    F1,

    /// <summary>
    /// The F2 function key.
    /// </summary>
    F2,

    /// <summary>
    /// The F3 function key.
    /// </summary>
    F3,

    /// <summary>
    /// The F4 function key.
    /// </summary>
    F4,

    /// <summary>
    /// The F5 function key.
    /// </summary>
    F5,

    /// <summary>
    /// The F6 function key.
    /// </summary>
    F6,

    /// <summary>
    /// The F7 function key.
    /// </summary>
    F7,

    /// <summary>
    /// The F8 function key.
    /// </summary>
    F8,

    /// <summary>
    /// The F9 function key.
    /// </summary>
    F9,

    /// <summary>
    /// The F10 function key.
    /// </summary>
    F10,

    /// <summary>
    /// The F11 function key.
    /// </summary>
    F11,

    /// <summary>
    /// The F12 function key.
    /// </summary>
    F12,
    #endregion

    /// <summary>
    /// Sentinel value representing the upper bound of valid key values.
    /// </summary>
    Count,
}
