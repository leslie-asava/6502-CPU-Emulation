using CPUTests.SampleRoms;
using LA6502.CPU;
using NUnit.Framework;

namespace CPUTests;

[TestFixture]
public class AdditionalSampleRomTests
{
    [Test]
    public void SubroutineRomRunsAndStoresItsReturnValue()
    {
        var memory = new Memory();
        SubroutineRom.LoadInto(memory);
        var cpu = new CPU();
        cpu.Reset(memory);

        for (var instruction = 0; instruction < 5; instruction++)
        {
            cpu.Step(memory);
        }

        Assert.That(cpu.PC, Is.EqualTo(0x8006));
        Assert.That(cpu.SP, Is.EqualTo(0xFF));
        Assert.That(memory[0x0200], Is.EqualTo(0x42));
    }

    [Test]
    public void MemoryCopyRomCopiesThreeBytesWithIndexedAddressing()
    {
        var memory = new Memory();
        MemoryCopyRom.LoadInto(memory);
        var cpu = new CPU();
        cpu.Reset(memory);

        for (var instruction = 0; instruction < 17; instruction++)
        {
            cpu.Step(memory);
        }

        Assert.That(cpu.PC, Is.EqualTo(0x800D));
        Assert.That(memory[0x0400], Is.EqualTo(0x11));
        Assert.That(memory[0x0401], Is.EqualTo(0x22));
        Assert.That(memory[0x0402], Is.EqualTo(0x33));
    }

    [Test]
    public void InterruptRomRunsItsIRQHandlerAndReturnsToProgram()
    {
        var memory = new Memory();
        InterruptRom.LoadInto(memory);
        var cpu = new CPU();
        cpu.Reset(memory);

        cpu.Step(memory); // CLI
        cpu.SetIRQLine(true);
        Assert.That(cpu.Step(memory), Is.EqualTo(7));
        cpu.SetIRQLine(false);
        cpu.Step(memory); // LDA in handler
        cpu.Step(memory); // RTI
        cpu.Step(memory); // NOP after CLI

        Assert.That(cpu.A, Is.EqualTo(0xAA));
        Assert.That(cpu.PC, Is.EqualTo(0x8002));
    }
}
