namespace Prisma.Core.Input;

internal enum EventType
{
    Digital,
    Analog,
    Accumulator,
    Release,
}

// Represents a notification related to a specific InputDevice.
internal readonly struct Event
{
    public required EventType Type { get; init; }
    public required InputDevice Device { get; init; }
    public required ulong Timestamp { get; init; }

    public int ControlIndex { get; init; }
    public float Data1 { get; init; }
    public float Data2 { get; init; }
}
