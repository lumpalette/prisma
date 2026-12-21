namespace Prisma.Core.Input;

/// <summary>
/// Specifies the physical keys of a keyboard based on the US QWERTY layout.
/// </summary>
public enum KeyCode
{
    /// <summary>
    /// Sentinel value representing an invalid key.
    /// </summary>
    None,

    // --- Control & Editing ---

    /// <summary>
    /// The Space bar key.
    /// </summary>
    Space,

    /// <summary>
    /// The Enter key in the main key block.
    /// </summary>
    Enter,

    /// <summary>
    /// The Tab key.
    /// </summary>
    Tab,

    /// <summary>
    /// The Backspace key (labeled "delete" on Mac keyboards).
    /// </summary>
    Backspace,

    /// <summary>
    /// The Escape key.
    /// </summary>
    Escape,

    /// <summary>
    /// The Insert key.
    /// </summary>
    Insert,

    /// <summary>
    /// The Forward Delete key.
    /// </summary>
    Delete,

    // --- Navigation ---

    /// <summary>
    /// The Home key.
    /// </summary>
    Home,

    /// <summary>
    /// The End key.
    /// </summary>
    End,

    /// <summary>
    /// The Page Up key.
    /// </summary>
    PageUp,

    /// <summary>
    /// The Page Down key.
    /// </summary>
    PageDown,

    /// <summary>
    /// The Up Arrow key.
    /// </summary>
    Up,

    /// <summary>
    /// The Down Arrow key.
    /// </summary>
    Down,

    /// <summary>
    /// The Left Arrow key.
    /// </summary>
    Left,

    /// <summary>
    /// The Right Arrow key.
    /// </summary>
    Right,

    // --- Letters ---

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

    // --- Digits ---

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

    // --- Punctuation & Symbols ---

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

    // --- Modifiers ---

    /// <summary>
    /// The Shift key on the left side of the keyboard.
    /// </summary>
    LeftShift,

    /// <summary>
    /// The Shift key on the right side of the keyboard.
    /// </summary>
    RightShift,

    /// <summary>
    /// The Ctrl key on the left side of the keyboard.
    /// </summary>
    LeftCtrl,

    /// <summary>
    /// The Ctrl key on the right side of the keyboard.
    /// </summary>
    RightCtrl,

    /// <summary>
    /// The Alt key on the left side of the keyboard.
    /// </summary>
    LeftAlt,

    /// <summary>
    /// The Alt key on the right side of the keyboard.
    /// </summary>
    RightAlt,

    /// <summary>
    /// The system "Meta" key (Windows on PC, Apple/Command on Mac, Super on Linux) on the left side of the keyboard.
    /// </summary>
    LeftMeta,

    /// <summary>
    /// The system "Meta" key (Windows on PC, Apple/Command on Mac, Super on Linux) on the right side of the keyboard.
    /// </summary>
    RightMeta,

    // --- Locks & System ---

    /// <summary>
    /// The Caps Lock key.
    /// </summary>
    CapsLock,

    /// <summary>
    /// The Num Lock key.
    /// </summary>
    NumLock,

    /// <summary>
    /// The Scroll Lock key.
    /// </summary>
    ScrollLock,

    /// <summary>
    /// The Print Screen key.
    /// </summary>
    PrintScreen,

    /// <summary>
    /// The Pause key.
    /// </summary>
    Pause,

    /// <summary>
    /// The Context Menu key.
    /// </summary>
    Menu,

    // --- Numpad ---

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
    /// The Enter key on the numeric keypad.
    /// </summary>
    NumpadEnter,

    // --- Function Keys ---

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

    /// <summary>
    /// Sentinel value representing the upper bound of valid key values.
    /// </summary>
    Count,
}
