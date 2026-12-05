using Godot;
using System;

namespace Prisma.Core.Input;

// A memory block that describes the state of the controls of an input device.
internal sealed class DeviceState
{
    private readonly ulong[] _digital;
    private readonly float[] _analog;
    private readonly Vector2[] _accumulator;
    private readonly Vector2[] _accumulatorSnapshot;

    public int DigitalCount { get; }
    public int AnalogCount { get; }
    public int AccumulatorCount { get; }

    public DeviceState(int digitalCount, int analogCount, int accumulatorCount)
    {
        _digital = new ulong[(digitalCount + 63) >> 6];
        _analog = new float[analogCount];
        _accumulator = new Vector2[accumulatorCount];
        _accumulatorSnapshot = new Vector2[accumulatorCount];

        DigitalCount = digitalCount;
        AnalogCount = analogCount;
        AccumulatorCount = accumulatorCount;
    }

    public bool ReadDigital(int index) => (_digital[index >> 6] & (1UL << index)) != 0;

    // Returns true if the state of the control changed.
    public bool WriteDigital(int index, bool value)
    {
        var word = index >> 6;
        var bit = 1UL << index;

        var hasValue = (_digital[word] & bit) != 0;

        if (hasValue == value)
        {
            return false;
        }

        if (value)
        {
            _digital[word] |= bit;
        }
        else
        {
            _digital[word] &= ~bit;
        }

        return true;
    }

    public float ReadAnalog(int index) => _analog[index];

    // Returns true if the state of the control changed.
    public bool WriteAnalog(int index, float value)
    {
        if (Mathf.IsEqualApprox(_analog[index], value))
        {
            return false;
        }

        _analog[index] = value;
        return true;
    }

    // Returns true if delta is not (0,0).
    public bool Accumulate(int index, Vector2 delta)
    {
        if (delta.IsZeroApprox())
        {
            return false;
        }

        _accumulator[index] += delta;
        return true;
    }

    // Reads from the accumulated delta captured at the last snapshot.
    public Vector2 ReadAccumulator(int index) => _accumulatorSnapshot[index];

    // Takes a snapshot of all accumulator controls and resets them.
    public void SnapshotAccumulators()
    {
        for (var i = 0; i < AccumulatorCount; i++)
        {
            _accumulatorSnapshot[i] = _accumulator[i];
            _accumulator[i] = Vector2.Zero;
        }
    }

    public void Reset()
    {
        Array.Clear(_digital);
        Array.Clear(_analog);
        Array.Clear(_accumulator);
        Array.Clear(_accumulatorSnapshot);
    }
}
