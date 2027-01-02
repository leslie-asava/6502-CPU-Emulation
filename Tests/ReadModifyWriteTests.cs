using LA6502.CPU;
using LA6502.Types;
using NUnit.Framework;

namespace CPUTests;

[TestFixture]
public class ReadModifyWriteTests
{
    [Test]
    public void ASL_ZeroPage_ReadsThenWritesWithCorrectCycles()
    {
        var bus = new ObservedBus();
        var cpu = new CPU
        {
            PC = 0x8000
        };
        bus.Write(0x8000, (byte)Opcodes.ASL_ZP);
        bus.Write(0x8001, 0x40);
        bus.Write(0x0040, 0x81);
        bus.ClearLog();

        var cycles = cpu.Step(bus);

        Assert.That(cycles, Is.EqualTo(5));
        Assert.That(cpu.IsFlagSet(cpu.StatusFlags, ProcessorFlags.C), Is.True);
        Assert.That(bus.Log, Is.EqualTo(new[]
        {
            "R:8000",
            "R:8001",
            "R:0040",
            "W:0040:81",
            "W:0040:02"
        }));
        Assert.That(bus.Read(0x0040), Is.EqualTo(0x02));
    }

    private sealed class ObservedBus : IBus
    {
        private readonly byte[] data = new byte[Memory.MAX_MEMORY];

        public List<string> Log { get; } = new();

        public byte Read(ushort address)
        {
            Log.Add($"R:{address:X4}");
            return data[address];
        }

        public void Write(ushort address, byte value)
        {
            Log.Add($"W:{address:X4}:{value:X2}");
            data[address] = value;
        }

        public void ClearLog() => Log.Clear();
    }
}
