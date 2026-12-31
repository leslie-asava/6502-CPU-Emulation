using LA6502.CPU;
using LA6502.Types;
using NUnit.Framework;

namespace CPUTests;

[TestFixture]
public class BranchConditionTests
{
    [TestCase(Opcodes.BPL, ProcessorFlags.N, false)]
    [TestCase(Opcodes.BMI, ProcessorFlags.N, true)]
    [TestCase(Opcodes.BVC, ProcessorFlags.V, false)]
    [TestCase(Opcodes.BVS, ProcessorFlags.V, true)]
    public void BranchCondition_TakenCasesUseSignedRelativeOffset(
        Opcodes opcode,
        ProcessorFlags flag,
        bool setFlag)
    {
        var memory = new Memory();
        var cpu = new CPU
        {
            PC = 0x8000
        };
        memory[0x8000] = (byte)opcode;
        memory[0x8001] = 0x02;

        if (setFlag)
        {
            cpu.SetFlag(flag);
        }
        else
        {
            cpu.ClearFlag(flag);
        }

        var cycles = cpu.Step(memory);

        Assert.That(cpu.PC, Is.EqualTo(0x8004));
        Assert.That(cycles, Is.EqualTo(3));
    }
}
