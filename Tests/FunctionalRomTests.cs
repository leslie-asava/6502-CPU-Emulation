using LA6502.CPU;
using NUnit.Framework;

namespace CPUTests;

[TestFixture]
public class FunctionalRomTests
{
    private const ushort StartAddress = 0x0400;
    private const ushort SuccessLoopAddress = 0x3469;
    // The ROM legitimately executes well over 20 million instructions before finishing.
    private const int MaximumInstructions = 200_000_000;

    [Test]
    public void Klaus6502FunctionalRomReachesSuccessLoop()
    {
        var imagePath = FindFunctionalRom();
        if (imagePath is null)
        {
            Assert.Ignore("Optional ROM not found. Download 6502_functional_test.bin into TestData\\6502.");
        }

        // Load the complete 64 KB image, then start at the address documented by Klaus's listing.
        var memory = new Memory();
        var image = File.ReadAllBytes(imagePath);
        Assert.That(image.Length, Is.EqualTo(Memory.MAX_MEMORY));
        for (var address = 0; address < image.Length; address++)
        {
            memory[(uint)address] = image[address];
        }

        var cpu = new CPU();
        cpu.Reset(memory);
        cpu.PC = StartAddress;

        ushort? previousPc = null;
        var repeatedPcCount = 0;
        // The success address is an intentional self-loop; other short self-loops indicate failure.
        for (var instruction = 0; instruction < MaximumInstructions; instruction++)
        {
            try
            {
                cpu.Step(memory);
            }
            catch (Exception exception)
            {
                Assert.Fail($"Functional ROM failed at PC 0x{cpu.PC:X4}: {exception.Message}");
            }

            if (cpu.PC == SuccessLoopAddress)
            {
                Assert.Pass($"Functional ROM reached success loop after {instruction + 1:N0} instructions.");
            }

            if (cpu.PC == previousPc)
            {
                repeatedPcCount++;
                if (repeatedPcCount >= 8)
                {
                    Assert.Fail(
                        $"Functional ROM entered a failure loop at PC 0x{cpu.PC:X4} " +
                        $"after {instruction + 1:N0} instructions. " +
                        $"A={cpu.A:X2} X={cpu.X:X2} Y={cpu.Y:X2} SP={cpu.SP:X2} P={cpu.StatusFlags:X2}.");
                }
            }
            else
            {
                previousPc = cpu.PC;
                repeatedPcCount = 0;
            }
        }

        Assert.Fail($"Functional ROM exceeded {MaximumInstructions:N0} instructions at PC 0x{cpu.PC:X4}.");
    }

    private static string? FindFunctionalRom()
    {
        var directory = new DirectoryInfo(TestContext.CurrentContext.TestDirectory);
        while (directory is not null)
        {
            var candidate = Path.Combine(directory.FullName, "TestData", "6502", "6502_functional_test.bin");
            if (File.Exists(candidate))
            {
                return candidate;
            }

            directory = directory.Parent;
        }

        return null;
    }
}
