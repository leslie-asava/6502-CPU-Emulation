using LA6502.CPU;
using LA6502.Types;
using NUnit.Framework;

namespace CPUTests
{
    [TestFixture]
    public class InstructionTests_Interrupts
    {
        private Memory memory = null!;
        private CPU cpu = null!;

        [SetUp]
        public void Setup()
        {
            memory = new Memory();
            cpu = new CPU();
            memory[0xFFFC] = 0x00;
            memory[0xFFFD] = 0x80;
            cpu.Reset(memory);
        }

        [Test]
        public void BRK_and_RTI_Execution()
        {
            // Set up interrupt vector at $FFFE/$FFFF -> $9000
            memory[0xFFFE] = 0x00;
            memory[0xFFFF] = 0x90;

            // At 0x8000: BRK (opcode 0x00), followed by 0xEA (padding/signature byte)
            cpu.PC = 0x8000;
            memory[0x8000] = (byte)Opcodes.BRK;
            memory[0x8001] = (byte)Opcodes.NOP;

            // At 0x9000: RTI
            memory[0x9000] = (byte)Opcodes.RTI;

            // Execute BRK
            cpu.Execute(Clock.OpcodeCycles[Opcodes.BRK], memory);

            Assert.That(cpu.PC, Is.EqualTo(0x9000), "PC should vector to $9000 upon BRK");
            Assert.That(cpu.IsFlagSet(cpu.StatusFlags, ProcessorFlags.I), Is.True, "Interrupt disable flag must be set by BRK");

            // Execute RTI
            cpu.Execute(Clock.OpcodeCycles[Opcodes.RTI], memory);

            // PC should return to 0x8002 (skipping the signature byte after BRK)
            Assert.That(cpu.PC, Is.EqualTo(0x8002), "RTI should restore PC to after the BRK signature byte");
        }
    }
}
