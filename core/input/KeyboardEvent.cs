using System.ComponentModel;

namespace Prisma.Core.Input;

/// <summary>
/// An input event for pressing or releasing a key on a <see cref="Keyboard"/>.
/// </summary>
public readonly struct KeyboardEvent : IDeviceEvent<Keyboard>
{
    /// <summary>
    /// Instantiates a new <see cref="KeyboardEvent"/> that updates the specified key.
    /// </summary>
    /// <param name="key">The key to update.</param>
    /// <param name="pressed">Whether the key is pressed or released.</param>
    /// <exception cref="InvalidEnumArgumentException">
    /// <paramref name="key"/> is invalid or does not correspond to an actual key.
    /// </exception>
    public KeyboardEvent(KeyCode key, bool pressed)
    {
        if (key is <= KeyCode.None or >= KeyCode.Count)
        {
            throw new InvalidEnumArgumentException($"'{key}' is not valid.");
        }

        Key = key;
        IsPressed = pressed;
    }

    /// <summary>
    /// Gets the key updated by the event.
    /// </summary>
    public KeyCode Key { get; }

    /// <summary>
    /// Gets a value indicating whether the key is presesd or released by the event.
    /// </summary>
    public bool IsPressed { get; }

    Event IDeviceEvent<Keyboard>.GetData(Keyboard device, ulong timestamp)
    {
        return new Event
        {
            Type = EventType.Digital,
            Device = device,
            Timestamp = timestamp,
            Data1 = IsPressed ? 1.0F : 0.0F
        };
    }
}
