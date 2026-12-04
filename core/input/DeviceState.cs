using Godot;
using System;

namespace Prisma.Core.Input;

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
        DigitalCount = digitalCount;
        AnalogCount = analogCount;
        AccumulatorCount = accumulatorCount;

        _digital = new ulong[(digitalCount + 63) >> 6];
        _analog = new float[analogCount];
        _accumulator = new Vector2[accumulatorCount];
        _accumulatorSnapshot = new Vector2[accumulatorCount];
    }

    public bool ReadDigital(int index)
    {
        ValidateDigitalIndex(index);
        return (_digital[index >> 6] & (1UL << index)) != 0;
    }

    // Sets the state of the specified digital control and returns true if it changed.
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

    // Sets the value of the specified analog control and returns true if it changed.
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

    // Adds a quantity to the specified accumulator, returns true if delta is not (0,0).
    public bool Accumulate(int index, Vector2 delta)
    {
        ValidateAccumulatorIndex(index);

        if (delta.IsEqualApprox(Vector2.Zero))
        {
            return false;
        }

        _accumulator[index] += delta;
        return true;
    }

    public Vector2 ReadAccumulator(int index)
    {
        ValidateAccumulatorIndex(index);
        return _accumulatorSnapshot[index];
    }

    // Takes a snapshot of all accumulators and resets them.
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

    private void ValidateDigitalIndex(int index)
    {
        if (DigitalCount == 0)
        {
            throw new InvalidOperationException("The device does not define any digital control.");
        }

        ArgumentOutOfRangeException.ThrowIfNegative(index);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(index, DigitalCount);
    }

    private void ValidateAnalogIndex(int index)
    {
        if (AnalogCount == 0)
        {
            throw new InvalidOperationException("The device does not define any analog control.");
        }

        ArgumentOutOfRangeException.ThrowIfNegative(index);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(index, AnalogCount);
    }

    private void ValidateAccumulatorIndex(int index)
    {
        if (AccumulatorCount == 0)
        {
            throw new InvalidOperationException("The device does not define any accumulator control.");
        }

        ArgumentOutOfRangeException.ThrowIfNegative(index);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(index, AccumulatorCount);
    }
}
