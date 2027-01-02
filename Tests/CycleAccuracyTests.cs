using LA6502.CPU;
using LA6502.Types;
using NUnit.Framework;

namespace CPUTests;

[TestFixture]
public class CycleAccuracyTests
{
    [Test]
    public void JSR_ConsumesSixCyclesAndPushesReturnAddress()
    {
        var memory = new Memory();
        var cpu = new CPU
        {
            PC = 0x8000,
            SP = 0xFF
        };
        memory[0x8000] = (byte)Opcodes.JSR;
        memory[0x8001] = 0x00;
        memory[0x8002] = 0x90;

        cpu.Execute(Clock.OpcodeCycles[Opcodes.JSR], memory);

        Assert.That(cpu.PC, Is.EqualTo(0x9000));
        Assert.That(cpu.SP, Is.EqualTo(0xFD));
        Assert.That(memory[0x01FF], Is.EqualTo(0x80));
        Assert.That(memory[0x01FE], Is.EqualTo(0x02));
        Assert.That(cpu.TotalCycles, Is.EqualTo(6));
    }

    [Test]
    public void RTS_ConsumesSixCyclesAndRestoresProgramCounter()
    {
        var memory = new Memory();
        var cpu = new CPU
        {
            PC = 0x9000,
            SP = 0xFD
        };
        memory[0x9000] = (byte)Opcodes.RTS;
        memory[0x01FE] = 0x02;
        memory[0x01FF] = 0x80;

        cpu.Execute(Clock.OpcodeCycles[Opcodes.RTS], memory);

        Assert.That(cpu.PC, Is.EqualTo(0x8003));
        Assert.That(cpu.SP, Is.EqualTo(0xFF));
        Assert.That(cpu.TotalCycles, Is.EqualTo(6));
    }

    [Test]
    public void RTI_ConsumesSixCyclesAndRestoresStatusAndProgramCounter()
    {
        var memory = new Memory();
        var cpu = new CPU
        {
            PC = 0x9000,
            SP = 0xFC
        };
        memory[0x9000] = (byte)Opcodes.RTI;
        memory[0x01FD] = 0xC3;
        memory[0x01FE] = 0x34;
        memory[0x01FF] = 0x12;

        cpu.Execute(Clock.OpcodeCycles[Opcodes.RTI], memory);

        Assert.That(cpu.PC, Is.EqualTo(0x1234));
        Assert.That(cpu.SP, Is.EqualTo(0xFF));
        Assert.That(cpu.StatusFlags, Is.EqualTo(0xE3));
        Assert.That(cpu.TotalCycles, Is.EqualTo(6));
    }

    [Test]
    public void BranchNotTakenConsumesTwoCycles()
    {
        var memory = new Memory();
        var cpu = new CPU { PC = 0x8000 };
        memory[0x8000] = (byte)Opcodes.BNE;
        memory[0x8001] = 0x7F;
        cpu.SetFlag(ProcessorFlags.Z);

        var cycles = cpu.Step(memory);

        Assert.That(cycles, Is.EqualTo(2));
        Assert.That(cpu.PC, Is.EqualTo(0x8002));
    }

    [Test]
    public void TakenBranchOnTheSamePageConsumesThreeCycles()
    {
        var memory = new Memory();
        var cpu = new CPU { PC = 0x8000 };
        memory[0x8000] = (byte)Opcodes.BNE;
        memory[0x8001] = 0x02;

        var cycles = cpu.Step(memory);

        Assert.That(cycles, Is.EqualTo(3));
        Assert.That(cpu.PC, Is.EqualTo(0x8004));
    }

    [Test]
    public void TakenBranchAcrossPageConsumesFourCycles()
    {
        var memory = new Memory();
        var cpu = new CPU { PC = 0x80FD };
        memory[0x80FD] = (byte)Opcodes.BNE;
        memory[0x80FE] = 0x01;

        var cycles = cpu.Step(memory);

        Assert.That(cycles, Is.EqualTo(4));
        Assert.That(cpu.PC, Is.EqualTo(0x8100));
    }
}
