using LA6502.CPU;
using LA6502.Types;
using NUnit.Framework;

namespace CPUTests;

[TestFixture]
public class ExecutionStepTests
{
    [Test]
    public void Step_ExecutesOneInstructionAndReturnsConsumedCycles()
    {
        var memory = new Memory();
        var cpu = new CPU
        {
            PC = 0x8000
        };
        memory[0x8000] = (byte)Opcodes.LDA_IM;
        memory[0x8001] = 0x7E;

        var cycles = cpu.Step(memory);

        Assert.That(cpu.A, Is.EqualTo(0x7E));
        Assert.That(cpu.PC, Is.EqualTo(0x8002));
        Assert.That(cycles, Is.EqualTo(2));
    }

    [Test]
    public void Step_ReturnsAdditionalCyclesForTakenPageCrossingBranch()
    {
        var memory = new Memory();
        var cpu = new CPU
        {
            PC = 0x80FE
        };
        cpu.SetFlag(ProcessorFlags.Z);
        memory[0x80FE] = (byte)Opcodes.BEQ;
        memory[0x80FF] = 0xFF;

        var cycles = cpu.Step(memory);

        Assert.That(cpu.PC, Is.EqualTo(0x80FF));
        Assert.That(cycles, Is.EqualTo(4));
    }

    [Test]
    public void Step_RejectsUnsupportedOpcodeWithAddress()
    {
        var memory = new Memory();
        var cpu = new CPU
        {
            PC = 0x8000
        };
        memory[0x8000] = 0x02;

        var exception = Assert.Throws<InvalidOperationException>(() => cpu.Step(memory));

        Assert.That(exception!.Message, Does.Contain("Unsupported opcode '0x02'"));
        Assert.That(exception.Message, Does.Contain("0x8000"));
    }
}
