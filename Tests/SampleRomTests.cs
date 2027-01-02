using CPUTests.SampleRoms;
using LA6502.CPU;
using NUnit.Framework;

namespace CPUTests;

[TestFixture]
public class SampleRomTests
{
    [Test]
    public void CounterRomRunsFromResetToItsHaltLoop()
    {
        var memory = new Memory();
        CounterRom.LoadInto(memory);
        var cpu = new CPU();

        cpu.Reset(memory);

        for (var instruction = 0; instruction < 25; instruction++)
        {
            cpu.Step(memory);
        }

        Assert.That(cpu.PC, Is.EqualTo(0x800F));
        Assert.That(cpu.A, Is.EqualTo(0x0F));
        Assert.That(cpu.X, Is.Zero);
        Assert.That(memory[0x0200], Is.EqualTo(0x0F));
        Assert.That(memory[0x0001], Is.Zero);
    }
}
