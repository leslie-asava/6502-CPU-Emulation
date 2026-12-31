using LA6502.CPU;
using LA6502.Types;
using NUnit.Framework;

namespace CPUTests;

[TestFixture]
public class AddressingBoundaryTests
{
    [Test]
    public void LDA_ZeroPageX_WrapsWithinZeroPage()
    {
        var memory = new Memory();
        var cpu = new CPU
        {
            PC = 0x8000,
            X = 0x01
        };
        memory[0x8000] = (byte)Opcodes.LDA_ZP_X;
        memory[0x8001] = 0xFF;
        memory[0x0000] = 0xA5;

        cpu.Execute(Clock.OpcodeCycles[Opcodes.LDA_ZP_X], memory);

        Assert.That(cpu.A, Is.EqualTo(0xA5));
        Assert.That(cpu.PC, Is.EqualTo(0x8002));
        Assert.That(cpu.TotalCycles, Is.EqualTo(4));
    }

    [Test]
    public void LDA_IndexedIndirect_WrapsPointerWithinZeroPage()
    {
        var memory = new Memory();
        var cpu = new CPU
        {
            PC = 0x8000,
            X = 0x01
        };
        memory[0x8000] = (byte)Opcodes.LDA_IND_X;
        memory[0x8001] = 0xFF;
        memory[0x0000] = 0x34;
        memory[0x0001] = 0x12;
        memory[0x1234] = 0x5A;

        cpu.Execute(Clock.OpcodeCycles[Opcodes.LDA_IND_X], memory);

        Assert.That(cpu.A, Is.EqualTo(0x5A));
        Assert.That(cpu.TotalCycles, Is.EqualTo(6));
    }

    [Test]
    public void LDA_IndirectIndexed_AddsPageCrossingCycle()
    {
        var memory = new Memory();
        var cpu = new CPU
        {
            PC = 0x8000,
            Y = 0x01
        };
        memory[0x8000] = (byte)Opcodes.LDA_IND_Y;
        memory[0x8001] = 0x80;
        memory[0x0080] = 0xFF;
        memory[0x0081] = 0x00;
        memory[0x0100] = 0x6B;

        cpu.Execute(Clock.OpcodeCycles[Opcodes.LDA_IND_Y], memory);

        Assert.That(cpu.A, Is.EqualTo(0x6B));
        Assert.That(cpu.TotalCycles, Is.EqualTo(6));
    }

    [Test]
    public void JMP_Absolute_FetchWordWrapsAtFFFF()
    {
        var memory = new Memory();
        var cpu = new CPU
        {
            PC = 0xFFFE
        };
        memory[0xFFFE] = (byte)Opcodes.JMP_ABS;
        memory[0xFFFF] = 0x34;
        memory[0x0000] = 0x12;

        cpu.Execute(Clock.OpcodeCycles[Opcodes.JMP_ABS], memory);

        Assert.That(cpu.PC, Is.EqualTo(0x1234));
        Assert.That(cpu.TotalCycles, Is.EqualTo(3));
    }

    [Test]
    public void NOP_WrapsProgramCounterAtFFFF()
    {
        var memory = new Memory();
        var cpu = new CPU
        {
            PC = 0xFFFF
        };
        memory[0xFFFF] = (byte)Opcodes.NOP;

        cpu.Execute(Clock.OpcodeCycles[Opcodes.NOP], memory);

        Assert.That(cpu.PC, Is.Zero);
        Assert.That(cpu.TotalCycles, Is.EqualTo(2));
    }

    [Test]
    public void BEQ_ReportsPageCrossingCycleAcrossAddressWrap()
    {
        var memory = new Memory();
        var cpu = new CPU
        {
            PC = 0xFFFE
        };
        cpu.SetFlag(ProcessorFlags.Z);
        memory[0xFFFE] = (byte)Opcodes.BEQ;
        memory[0xFFFF] = 0xFF;

        cpu.Execute(4, memory);

        Assert.That(cpu.PC, Is.EqualTo(0xFFFF));
        Assert.That(cpu.TotalCycles, Is.EqualTo(4));
    }
}
