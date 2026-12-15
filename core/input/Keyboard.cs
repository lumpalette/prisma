using Godot;
using System;

namespace Prisma.Core.Input;

/// <summary>
/// Represents a standard 101/102-key US QWERTY keyboard.
/// </summary>
public sealed class Keyboard : InputDevice
{
    private const int PageSize = 256;
    private const int Page0 = 0 * PageSize; // Printable keys (A, Z, Space, ...).
    private const int Page1 = 1 * PageSize; // Special keys (Enter, Backspace, ...)
    private const int Page2 = 2 * PageSize; // Location keys (Left shift, Right control, ...).
    private const int KeyCount = (PageSize * 2) + 8;

    private readonly KeyControl?[] _controls = new KeyControl[KeyCount];

    internal Keyboard(int nativeId)
        : base(new DeviceLayout { Digitals = KeyCount }, nativeId)
    {
    }

    /// <summary>
    /// Gets the <see cref="KeyControl"/> associated with the specified key.
    /// </summary>
    /// <param name="key">The key to access.</param>
    /// <returns>The <see cref="KeyControl"/> corresponding to the specified key.</returns>
    /// <exception cref="ArgumentException"><paramref name="key"/> does not correspond to a physical key.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="key"/> is unknown or invalid.</exception>
    public KeyControl this[Key key] => this[key, KeyLocation.Unspecified];

    /// <summary>
    /// Gets the <see cref="KeyControl"/> associated with the specified key at the specified location.
    /// </summary>
    /// <param name="key">The key to access.</param>
    /// <param name="location">
    /// Whether to access the left or right version of the key, or <see cref="KeyLocation.Unspecified"/> for keys with
    /// one version, or to access the combination of both sides.
    /// </param>
    /// <returns>The <see cref="KeyControl"/> corresponding to the specified key and location.</returns>
    /// <exception cref="ArgumentException">
    /// <paramref name="key"/> does not correspond to a physical key or does not have a left or right version.
    /// </exception>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Either <paramref name="key"/> or <paramref name="location"/> are unknown or invalid.
    /// </exception>
    public KeyControl this[Key key, KeyLocation location]
    {
        get
        {
            ValidateKey(key);
            ValidateKeyLocation(key, location);

            int index = ToKeyIndex(key, location);

            return _controls[index] ??= new KeyControl(this, index, key, location);
        }
    }

    private static int ToKeyIndex(Key key, KeyLocation location)
    {
        // Pure magic idk
        var code = (int)key;

        if (location != KeyLocation.Unspecified)
        {
            // Assume a left/right version exists for this key; validation happens in the public API.
            var modifier = code - (int)Key.Shift;
            return Page2 + (modifier * 2) + (int)location - 1;
        }

        if ((code & (int)Key.Special) != 0)
        {
            return Page1 + (code & ~(int)Key.Special);
        }

        return Page0 + code;
    }

    private static void ValidateKey(Key key)
    {
        if (key is Key.None or Key.Special or Key.Backtab)
        {
            throw new ArgumentException($"'{key}' does not correspond to a physical key.", nameof(key));
        }

        if ((uint)((int)key & ~(int)Key.Special) >= PageSize)
        {
            throw new ArgumentOutOfRangeException(nameof(key), key, "Unknown or invalid key.");
        }
    }

    private static void ValidateKeyLocation(Key key, KeyLocation location)
    {
        if (location == KeyLocation.Unspecified)
        {
            return;
        }

        if (location is KeyLocation.Left or KeyLocation.Right)
        {
            if (key is not (Key.Shift or Key.Ctrl or Key.Meta or Key.Alt))
            {
                throw new ArgumentException($"'{key}' does not have a left or right version.", nameof(key));
            }

            return;
        }

        throw new ArgumentOutOfRangeException(nameof(location), location, $"Unknown or invalid key location.");
    }
}
