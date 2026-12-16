using System;

namespace Prisma.Core.Input;

/// <summary>
/// Represents a standard 101/102-key US QWERTY keyboard.
/// </summary>
public sealed class Keyboard : InputDevice
{
    private readonly KeyControl?[] _controls = new KeyControl?[(int)Key.Count];

    internal Keyboard(int nativeId)
        : base(new DeviceLayout { Digitals = (int)Key.Count }, nativeId)
    {
    }

    /// <summary>
    /// Gets the <see cref="KeyControl"/> for the specified key.
    /// </summary>
    /// <param name="key">The key to access.</param>
    /// <returns>
    /// The <see cref="KeyControl"/> for the specified key.
    /// </returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="key"/> is unknown or invalid.</exception>
    public KeyControl this[Key key]
    {
        get
        {
            if (!key.IsValid)
            {
                throw new ArgumentOutOfRangeException(nameof(key), key, "Unknown or invalid key.");
            }

            return _controls[(int)key] ??= new KeyControl(this, key);
        }
    }
}
