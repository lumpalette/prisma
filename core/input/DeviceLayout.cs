namespace Prisma.Core.Input;

// Describes the number of controls available for an input device.
internal readonly record struct DeviceLayout(int Digitals, int Analogs, int Accumulators);
