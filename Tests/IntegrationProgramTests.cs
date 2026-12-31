using LA6502.CPU;
using LA6502.Types;
using NUnit.Framework;

namespace CPUTests;

[TestFixture]
public class IntegrationProgramTests
{
    [Test]
    public void LoopProgramUpdatesMemoryAndTerminates()
    {
        var memory = new Memory();
        var cpu = new CPU
        {
            PC = 0x8000,
            SP = 0xFF
        };

        memory[0x8000] = (byte)Opcodes.LDA_IM;
        memory[0x8001] = 0x00;
        memory[0x8002] = (byte)Opcodes.STA_ABS;
        memory[0x8003] = 0x00;
        memory[0x8004] = 0x02;
        memory[0x8005] = (byte)Opcodes.LDX_IM;
        memory[0x8006] = 0x03;
        memory[0x8007] = (byte)Opcodes.INC_ABS;
        memory[0x8008] = 0x00;
        memory[0x8009] = 0x02;
        memory[0x800A] = (byte)Opcodes.DEX;
        memory[0x800B] = (byte)Opcodes.BNE;
        memory[0x800C] = 0xFA;

        cpu.Execute(Clock.OpcodeCycles[Opcodes.LDA_IM], memory);
        cpu.Execute(Clock.OpcodeCycles[Opcodes.STA_ABS], memory);
        cpu.Execute(Clock.OpcodeCycles[Opcodes.LDX_IM], memory);

        for (var iteration = 0; iteration < 3; iteration++)
        {
            cpu.Execute(Clock.OpcodeCycles[Opcodes.INC_ABS], memory);
            cpu.Execute(Clock.OpcodeCycles[Opcodes.DEX], memory);
            cpu.Execute(Clock.OpcodeCycles[Opcodes.BNE], memory);
        }

        Assert.That(cpu.PC, Is.EqualTo(0x800D));
        Assert.That(cpu.X, Is.Zero);
        Assert.That(memory[0x0200], Is.EqualTo(0x03));
        Assert.That(cpu.IsFlagSet(cpu.StatusFlags, ProcessorFlags.Z), Is.True);
    }
}
