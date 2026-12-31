using LA6502.CPU;
using LA6502.Types;
using NUnit.Framework;

namespace CPUTests;

[TestFixture]
public class HardwareInterruptTests
{
    [Test]
    public void IRQ_IsMaskedUntilInterruptDisableIsCleared()
    {
        var memory = new Memory();
        var cpu = new CPU
        {
            PC = 0x8000,
            SP = 0xFF,
            StatusFlags = 1 << (int)ProcessorFlags.I
        };
        memory[0x8000] = (byte)Opcodes.NOP;
        memory[0xFFFE] = 0x00;
        memory[0xFFFF] = 0x90;

        cpu.SetIRQLine(true);

        Assert.That(cpu.Step(memory), Is.EqualTo(2));
        Assert.That(cpu.PC, Is.EqualTo(0x8001));

        cpu.ClearFlag(ProcessorFlags.I);

        Assert.That(cpu.Step(memory), Is.EqualTo(7));
        Assert.That(cpu.PC, Is.EqualTo(0x9000));
        Assert.That(cpu.SP, Is.EqualTo(0xFC));
        Assert.That(memory[0x01FD], Is.EqualTo(0x20));
    }

    [Test]
    public void IRQ_UsesVectorAndRTIRestoresState()
    {
        var memory = new Memory();
        var cpu = new CPU
        {
            PC = 0x8123,
            SP = 0xFF,
            StatusFlags = (byte)(1 << (int)ProcessorFlags.C)
        };
        memory[0xFFFE] = 0x00;
        memory[0xFFFF] = 0x90;
        memory[0x9000] = (byte)Opcodes.RTI;

        cpu.SetIRQLine(true);
        Assert.That(cpu.Step(memory), Is.EqualTo(7));

        Assert.That(cpu.PC, Is.EqualTo(0x9000));
        Assert.That(memory[0x01FF], Is.EqualTo(0x81));
        Assert.That(memory[0x01FE], Is.EqualTo(0x23));
        Assert.That(memory[0x01FD], Is.EqualTo(0x21));

        cpu.SetIRQLine(false);
        Assert.That(cpu.Step(memory), Is.EqualTo(6));

        Assert.That(cpu.PC, Is.EqualTo(0x8123));
        Assert.That(cpu.SP, Is.EqualTo(0xFF));
        Assert.That(cpu.StatusFlags, Is.EqualTo(0x21));
    }

    [Test]
    public void NMI_TakesPriorityOverIRQAndIgnoresInterruptMask()
    {
        var memory = new Memory();
        var cpu = new CPU
        {
            PC = 0x8000,
            SP = 0xFF,
            StatusFlags = (byte)(1 << (int)ProcessorFlags.I)
        };
        memory[0xFFFA] = 0x00;
        memory[0xFFFB] = 0x90;
        memory[0xFFFE] = 0x00;
        memory[0xFFFF] = 0xA0;

        cpu.SetIRQLine(true);
        cpu.RequestNMI();

        Assert.That(cpu.Step(memory), Is.EqualTo(7));
        Assert.That(cpu.PC, Is.EqualTo(0x9000));

        cpu.SetIRQLine(false);
        memory[0x9000] = (byte)Opcodes.NOP;
        Assert.That(cpu.Step(memory), Is.EqualTo(2));
        Assert.That(cpu.PC, Is.EqualTo(0x9001));
    }
}
