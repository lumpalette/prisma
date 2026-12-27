using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Prisma.Core.Input;

// A memory block that describes the state of the controls of an input device.
internal sealed class DeviceState
{
    //
    // The blob (bleb) of memory has the following layout:
    //
    // 1. Write block - written as events arrive:
    //    1.1. Digital values (stored as bitmasks)
    //    1.2. Analog values (two floats per ulong)
    //    1.3. Rising edges (stored as bitmasks)
    //    1.4. Falling edges (stored as bitmasks)
    //    1.5. Accumulators (two X,Y floats per ulong)
    //
    // 2. Read block - read by queries, follows the same layout as above.
    //
    // Snapshot() copies the write block into the read block and then resets the sub-blocks 1.3 to 1.5.
    //
    private readonly ulong[] _bleb; // bleb :))

    public DeviceState(int digitals, int analogs, int accumulators)
    {
        DigitalWords = (digitals + 63) >> 6; // 64 controls per word
        AnalogWords = (analogs + 1) >> 1;    // 2 controls per word
        AccumulatorWords = accumulators;     // 1 control per word

        _bleb = new ulong[BlockSize * 2];
    }

    public event Action? Released;
    public event Action? WasReset;

    private int DigitalWords { get; }
    private int AnalogWords { get; }
    private int AccumulatorWords { get; }

    // --- Block lengths ----
    private int AnalogOffset => DigitalWords;
    private int RisingOffset => DigitalWords + AnalogWords;
    private int FallingOffset => RisingOffset + DigitalWords;
    private int AccumulatorOffset => FallingOffset + DigitalWords;
    private int BlockSize => DigitalWords + AnalogWords + DigitalWords + DigitalWords + AccumulatorWords;

    public void Snapshot()
    {
        Array.Copy(_bleb, 0, _bleb, BlockSize, BlockSize);
        Array.Clear(_bleb, RisingOffset, BlockSize - RisingOffset);
    }

    public void Release()
    {
        for (var i = 0; i < DigitalWords; i++)
        {
            _bleb[i + FallingOffset] |= _bleb[i];
            _bleb[i] = 0UL;
        }

        Array.Clear(_bleb, AnalogOffset, AnalogWords);
        Released?.Invoke();
    }

    public void Reset()
    {
        Array.Clear(_bleb);
        WasReset?.Invoke();
    }

    // --- Digital controls ---
    public bool ReadDigital(int index)
    {
        return IsBitSet(index, BlockSize);
    }

    public bool ReadRisingEdge(int index)
    {
        return IsBitSet(index, BlockSize + RisingOffset);
    }

    public bool ReadFallingEdge(int index)
    {
        return IsBitSet(index, BlockSize + FallingOffset);
    }

    public bool ReadAnyDigital()
    {
        return IsAnyBitSet(BlockSize, DigitalWords);
    }

    public bool ReadAnyRisingEdge()
    {
        return IsAnyBitSet(BlockSize + RisingOffset, DigitalWords);
    }

    public bool ReadAnyFallingEdge()
    {
        return IsAnyBitSet(BlockSize + FallingOffset, DigitalWords);
    }

    public void WriteDigital(int index, bool value)
    {
        if (IsBitSet(index, 0) == value)
        {
            return;
        }

        int wordIndex = index >> 6;
        ulong bitmask = 1UL << index;

        if (value)
        {
            _bleb[wordIndex] |= bitmask;
            _bleb[wordIndex + RisingOffset] |= bitmask;
        }
        else
        {
            _bleb[wordIndex] &= ~bitmask;
            _bleb[wordIndex + FallingOffset] |= bitmask;
        }
    }

    private bool IsBitSet(int index, int offset)
    {
        return (_bleb[(index >> 6) + offset] & (1UL << index)) != 0;
    }

    private bool IsAnyBitSet(int start, int length)
    {
        return _bleb.AsSpan(start, length).ContainsAnyExcept(0UL);
    }

    // --- Analog controls ---
    public float ReadAnalog(int index)
    {
        ulong word = _bleb[BlockSize + AnalogOffset + (index >> 1)];
        var bits = (uint)(word >> ((index & 1) << 5));

        return Unsafe.BitCast<uint, float>(bits);
    }

    public void WriteAnalog(int index, float value)
    {
        ref ulong word = ref _bleb[AnalogOffset + (index >> 1)];
        int shift = (index & 1) << 5;

        word = (word & ~(0xFFFFFFFFUL << shift)) | ((ulong)Unsafe.BitCast<float, uint>(value) << shift);
    }

    // --- Accumulator controls ---
    public ReadOnlySpan<float> ReadAccumulator(int index)
    {
        return MemoryMarshal.Cast<ulong, float>(_bleb.AsSpan(BlockSize + AccumulatorOffset + index, 1));
    }

    public void WriteAccumulator(int index, float x, float y)
    {
        Span<float> accum = MemoryMarshal.Cast<ulong, float>(_bleb.AsSpan(AccumulatorOffset + index, 1));
        accum[0] += x;
        accum[1] += y;
    }
}
