using LA6502.CPU;
using LA6502.Types;
using NUnit.Framework;

namespace CPUTests;

[TestFixture]
public class BusObservationTests
{
    [Test]
    public void LDA_AbsoluteX_ReadsOpcodeOperandsThenIndexedData()
    {
        var bus = new ObservedBus();
        var cpu = new CPU
        {
            PC = 0x8000,
            X = 0x01
        };
        bus.Write(0x8000, (byte)Opcodes.LDA_ABS_X);
        bus.Write(0x8001, 0xFF);
        bus.Write(0x8002, 0x00);
        bus.Write(0x0100, 0x42);
        bus.ClearLog();

        cpu.Execute(Clock.OpcodeCycles[Opcodes.LDA_ABS_X], bus);

        Assert.That(cpu.A, Is.EqualTo(0x42));
        Assert.That(bus.Log, Is.EqualTo(new[]
        {
            "R:8000",
            "R:8001",
            "R:8002",
            "R:0100"
        }));
    }

    [Test]
    public void STA_AbsoluteX_WritesOnlyAfterFetchingOperands()
    {
        var bus = new ObservedBus();
        var cpu = new CPU
        {
            PC = 0x8000,
            X = 0x01,
            A = 0x42
        };
        bus.Write(0x8000, (byte)Opcodes.STA_ABS_X);
        bus.Write(0x8001, 0xFF);
        bus.Write(0x8002, 0x00);
        bus.ClearLog();

        cpu.Execute(Clock.OpcodeCycles[Opcodes.STA_ABS_X], bus);

        Assert.That(bus.Log, Is.EqualTo(new[]
        {
            "R:8000",
            "R:8001",
            "R:8002",
            "W:0100:42"
        }));
        Assert.That(bus.Read(0x0100), Is.EqualTo(0x42));
    }

    [Test]
    public void JMP_Indirect_UsesTheNmosPageWrapWhenReadingTarget()
    {
        var bus = new ObservedBus();
        var cpu = new CPU { PC = 0x8000 };
        bus.Write(0x8000, (byte)Opcodes.JMP_IND);
        bus.Write(0x8001, 0xFF);
        bus.Write(0x8002, 0x12);
        bus.Write(0x12FF, 0x34);
        bus.Write(0x1200, 0x56);
        bus.ClearLog();

        cpu.Step(bus);

        Assert.That(cpu.PC, Is.EqualTo(0x5634));
        Assert.That(bus.Log, Is.EqualTo(new[]
        {
            "R:8000",
            "R:8001",
            "R:8002",
            "R:12FF",
            "R:1200"
        }));
    }

    [Test]
    public void LDA_IndirectY_WrapsTheZeroPagePointerHighByte()
    {
        var bus = new ObservedBus();
        var cpu = new CPU { PC = 0x8000, Y = 0x01 };
        bus.Write(0x8000, (byte)Opcodes.LDA_IND_Y);
        bus.Write(0x8001, 0xFF);
        bus.Write(0x00FF, 0x00);
        bus.Write(0x0000, 0x01);
        bus.Write(0x0101, 0x42);
        bus.ClearLog();

        cpu.Step(bus);

        Assert.That(cpu.A, Is.EqualTo(0x42));
        Assert.That(bus.Log, Is.EqualTo(new[]
        {
            "R:8000",
            "R:8001",
            "R:00FF",
            "R:0000",
            "R:0101"
        }));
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
