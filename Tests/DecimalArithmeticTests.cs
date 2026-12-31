using LA6502.CPU;
using LA6502.Types;
using NUnit.Framework;

namespace CPUTests;

[TestFixture]
public class DecimalArithmeticTests
{
    [Test]
    public void ADC_Decimal_CarriesAndPreservesBinaryStatusSemantics()
    {
        var memory = new Memory();
        var cpu = new CPU
        {
            A = 0x45
        };
        memory[0xFFFC] = 0xFC;
        memory[0xFFFD] = 0xFF;
        cpu.Reset(memory);
        cpu.A = 0x45;
        cpu.SetFlag(ProcessorFlags.D);
        memory[0xFFFC] = (byte)Opcodes.ADC_IM;
        memory[0xFFFD] = 0x55;

        cpu.Execute(Clock.OpcodeCycles[Opcodes.ADC_IM], memory);

        Assert.That(cpu.A, Is.EqualTo(0x00));
        Assert.That(cpu.IsFlagSet(cpu.StatusFlags, ProcessorFlags.C), Is.True);
        Assert.That(cpu.IsFlagSet(cpu.StatusFlags, ProcessorFlags.V), Is.True);
        Assert.That(cpu.IsFlagSet(cpu.StatusFlags, ProcessorFlags.N), Is.True);
        Assert.That(cpu.IsFlagSet(cpu.StatusFlags, ProcessorFlags.Z), Is.False);
    }

    [Test]
    public void SBC_Decimal_BorrowsAndPreservesBinaryStatusSemantics()
    {
        var memory = new Memory();
        var cpu = new CPU();
        memory[0xFFFC] = 0xFC;
        memory[0xFFFD] = 0xFF;
        cpu.Reset(memory);
        cpu.A = 0x00;
        cpu.SetFlag(ProcessorFlags.C);
        cpu.SetFlag(ProcessorFlags.D);
        memory[0xFFFC] = (byte)Opcodes.SBC_IM;
        memory[0xFFFD] = 0x01;

        cpu.Execute(Clock.OpcodeCycles[Opcodes.SBC_IM], memory);

        Assert.That(cpu.A, Is.EqualTo(0x99));
        Assert.That(cpu.IsFlagSet(cpu.StatusFlags, ProcessorFlags.C), Is.False);
        Assert.That(cpu.IsFlagSet(cpu.StatusFlags, ProcessorFlags.V), Is.False);
        Assert.That(cpu.IsFlagSet(cpu.StatusFlags, ProcessorFlags.N), Is.True);
        Assert.That(cpu.IsFlagSet(cpu.StatusFlags, ProcessorFlags.Z), Is.False);
    }
}
