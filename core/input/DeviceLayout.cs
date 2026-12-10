namespace Prisma.Core.Input;

// Describes the number of controls available for an input device.
internal readonly struct DeviceLayout(int digitals, int analogs, int accumulators)
{
    public int Digitals { get; } = digitals;

    public int Analogs { get; } = analogs;

    public int Accumulators { get; } = accumulators;
}
