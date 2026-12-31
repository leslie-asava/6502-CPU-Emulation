using LA6502.CPU;
using LA6502.Types;
using NUnit.Framework;

namespace CPUTests;

[TestFixture]
public class InterruptBehaviorTests
{
    [Test]
    public void ResetLoadsVectorAndInitializesProcessorState()
    {
        var memory = new Memory();
        var cpu = new CPU
        {
            A = 0xAA,
            X = 0xBB,
            Y = 0xCC,
            SP = 0x10,
            StatusFlags = 0xFF
        };
        memory[0xFFFC] = 0x34;
        memory[0xFFFD] = 0x12;

        cpu.Reset(memory);

        Assert.That(cpu.PC, Is.EqualTo(0x1234));
        Assert.That(cpu.SP, Is.EqualTo(0xFF));
        Assert.That(cpu.A, Is.Zero);
        Assert.That(cpu.X, Is.Zero);
        Assert.That(cpu.Y, Is.Zero);
        Assert.That(cpu.StatusFlags, Is.EqualTo(1 << (int)ProcessorFlags.I));
        Assert.That(cpu.TotalCycles, Is.Zero);
    }

    [Test]
    public void BRK_PushesReturnAddressAndStatusForRTI()
    {
        var memory = new Memory();
        var cpu = new CPU();
        memory[0xFFFC] = 0x00;
        memory[0xFFFD] = 0x80;
        memory[0xFFFE] = 0x00;
        memory[0xFFFF] = 0x90;
        memory[0x8000] = (byte)Opcodes.BRK;
        memory[0x8001] = (byte)Opcodes.NOP;
        memory[0x9000] = (byte)Opcodes.RTI;
        cpu.Reset(memory);

        cpu.Execute(Clock.OpcodeCycles[Opcodes.BRK], memory);

        Assert.That(cpu.PC, Is.EqualTo(0x9000));
        Assert.That(cpu.SP, Is.EqualTo(0xFC));
        Assert.That(memory[0x01FF], Is.EqualTo(0x80));
        Assert.That(memory[0x01FE], Is.EqualTo(0x02));
        Assert.That(memory[0x01FD], Is.EqualTo(0x34));
        Assert.That(cpu.TotalCycles, Is.EqualTo(7));

        cpu.Execute(Clock.OpcodeCycles[Opcodes.RTI], memory);

        Assert.That(cpu.PC, Is.EqualTo(0x8002));
        Assert.That(cpu.SP, Is.EqualTo(0xFF));
        Assert.That(cpu.StatusFlags, Is.EqualTo(0x24));
        Assert.That(cpu.TotalCycles, Is.EqualTo(13));
    }
}
