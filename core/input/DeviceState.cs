using Godot;
using System;

namespace Prisma.Core.Input;

internal sealed class DeviceState
{
    private readonly ulong[] _digital;
    private readonly float[] _analog;
    private readonly Vector2[][] _accumulator; // Indexed by [clock_type][source]
    private readonly Vector2[][] _accumulatorSnapshot; // Indexed the same as above.

    public int DigitalCount { get; }
    public int AnalogCount { get; }
    public int AccumulatorCount { get; }

    public DeviceState(int digitalCount, int analogCount, int accumulatorCount)
    {
        DigitalCount = digitalCount;
        AnalogCount = analogCount;
        AccumulatorCount = accumulatorCount;

        _digital = new ulong[(digitalCount + 63) >> 6];
        _analog = new float[analogCount];

        _accumulator = new Vector2[(int)ClockType.Max][];
        _accumulatorSnapshot = new Vector2[(int)ClockType.Max][];

        for (var i = 0; i < (int)ClockType.Max; i++)
        {
            _accumulator[i] = new Vector2[accumulatorCount];
            _accumulatorSnapshot[i] = new Vector2[accumulatorCount];
        }
    }

    public bool ReadDigital(int index)
    {
        ValidateDigitalIndex(index);
        return (_digital[index >> 6] & (1UL << index)) != 0;
    }

    // Sets the state of the specified digital source and returns true if it changed.
    public bool WriteDigital(int index, bool value)
    {
        ValidateDigitalIndex(index);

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

    public float ReadAnalog(int index)
    {
        ValidateAnalogIndex(index);
        return _analog[index];
    }

    // Sets the value of the specified analog source and returns true if it changed.
    public bool WriteAnalog(int index, float value)
    {
        ValidateAnalogIndex(index);

        if (Mathf.IsEqualApprox(_analog[index], value))
        {
            return false;
        }

        _analog[index] = value;
        return true;
    }

    // Adds a quantity to the specified accumulator for all clock types, returns true if delta is not (0,0).
    public bool Accumulate(int index, Vector2 delta)
    {
        ValidateAccumulatorIndex(index);

        if (delta.IsEqualApprox(Vector2.Zero))
        {
            return false;
        }

        for (var i = 0; i < (int)ClockType.Max; i++)
        {
            _accumulator[i][index] += delta;
        }

        return true;
    }

    public Vector2 ReadAccumulator(int index, ClockType clock)
    {
        ValidateAccumulatorIndex(index);
        return _accumulatorSnapshot[(int)clock][index];
    }

    // Takes a snapshot of all accumulators of the specified type of clock and resets them.
    public void SnapshotAccumulators(ClockType clock)
    {
        var accum = _accumulator[(int)clock];
        var snaps = _accumulatorSnapshot[(int)clock];

        for (var i = 0; i < AccumulatorCount; i++)
        {
            snaps[i] = accum[i];
            accum[i] = Vector2.Zero;
        }
    }

    public void Reset()
    {
        Array.Clear(_digital);
        Array.Clear(_analog);

        for (var i = 0; i < (int)ClockType.Max; i++)
        {
            Array.Clear(_accumulator[i]);
            Array.Clear(_accumulatorSnapshot[i]);
        }
    }

    private void ValidateDigitalIndex(int index)
    {
        if (DigitalCount == 0)
        {
            throw new InvalidOperationException("The device does not define any digital source.");
        }

        ArgumentOutOfRangeException.ThrowIfNegative(index);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(index, DigitalCount);
    }

    private void ValidateAnalogIndex(int index)
    {
        if (AnalogCount == 0)
        {
            throw new InvalidOperationException("The device does not define any analog source.");
        }

        ArgumentOutOfRangeException.ThrowIfNegative(index);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(index, AnalogCount);
    }

    private void ValidateAccumulatorIndex(int index)
    {
        if (AccumulatorCount == 0)
        {
            throw new InvalidOperationException("The device does not define any accumulator source.");
        }

        ArgumentOutOfRangeException.ThrowIfNegative(index);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(index, AccumulatorCount);
    }
}
