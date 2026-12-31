using LA6502.CPU;
using LA6502.Types;
using NUnit.Framework;

namespace CPUTests;

[TestFixture]
public class BusAbstractionTests
{
    [Test]
    public void CPU_ExecutesAgainstAnyIBusImplementation()
    {
        var bus = new RecordingBus();
        var cpu = new CPU();
        bus.Write(0xFFFC, 0x00);
        bus.Write(0xFFFD, 0x80);
        bus.Write(0x8000, (byte)Opcodes.LDA_IM);
        bus.Write(0x8001, 0x7E);

        cpu.Reset(bus);
        cpu.Execute(Clock.OpcodeCycles[Opcodes.LDA_IM], bus);

        Assert.That(cpu.A, Is.EqualTo(0x7E));
        Assert.That(bus.ReadCount, Is.GreaterThan(0));
        Assert.That(bus.WriteCount, Is.EqualTo(4));
    }

    private sealed class RecordingBus : IBus
    {
        private readonly byte[] data = new byte[Memory.MAX_MEMORY];

        public int ReadCount { get; private set; }
        public int WriteCount { get; private set; }

        public byte Read(ushort address)
        {
            ReadCount++;
            return data[address];
        }

        public void Write(ushort address, byte value)
        {
            WriteCount++;
            data[address] = value;
        }
    }
}
