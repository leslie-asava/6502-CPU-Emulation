using LA6502.CPU;
using LA6502.Types;
using NUnit.Framework;

namespace CPUTests
{
    [TestFixture]
    public class InstructionTests_BranchAndJump
    {
        private Memory memory = null!;
        private CPU cpu = null!;

        [SetUp]
        public void Setup()
        {
            memory = new Memory();
            cpu = new CPU();
            memory[0xFFFC] = 0xFC;
            memory[0xFFFD] = 0xFF;
            cpu.Reset(memory);
        }

        [Test]
        public void BEQ_BranchTaken_WhenZeroFlagSet()
        {
            cpu.SetFlag(ProcessorFlags.Z);
            cpu.PC = 0x8000;
            memory[0x8000] = (byte)Opcodes.BEQ;
            memory[0x8001] = 0x05; // Offset +5

            cpu.Execute(Clock.OpcodeCycles[Opcodes.BEQ], memory);

            // PC should be 0x8002 + 5 = 0x8007
            Assert.That(cpu.PC, Is.EqualTo(0x8007));
        }

        [Test]
        public void BEQ_BranchNotTaken_WhenZeroFlagClear()
        {
            cpu.ClearFlag(ProcessorFlags.Z);
            cpu.PC = 0x8000;
            memory[0x8000] = (byte)Opcodes.BEQ;
            memory[0x8001] = 0x05;

            cpu.Execute(Clock.OpcodeCycles[Opcodes.BEQ], memory);

            Assert.That(cpu.PC, Is.EqualTo(0x8002));
        }

        [Test]
        public void BNE_BranchTaken_BackwardJump()
        {
            cpu.ClearFlag(ProcessorFlags.Z);
            cpu.PC = 0x8010;
            memory[0x8010] = (byte)Opcodes.BNE;
            memory[0x8011] = unchecked((byte)-4); // Offset -4 (sbyte)

            cpu.Execute(Clock.OpcodeCycles[Opcodes.BNE], memory);

            // PC was 0x8012 + (-4) = 0x800E
            Assert.That(cpu.PC, Is.EqualTo(0x800E));
        }

        [Test]
        public void BCS_BCC_BranchesOnCarryFlag()
        {
            cpu.SetFlag(ProcessorFlags.C);
            cpu.PC = 0x8000;
            memory[0x8000] = (byte)Opcodes.BCS;
            memory[0x8001] = 0x10;

            cpu.Execute(Clock.OpcodeCycles[Opcodes.BCS], memory);
            Assert.That(cpu.PC, Is.EqualTo(0x8012));

            cpu.ClearFlag(ProcessorFlags.C);
            cpu.PC = 0x8000;
            memory[0x8000] = (byte)Opcodes.BCC;
            memory[0x8001] = 0x10;

            cpu.Execute(Clock.OpcodeCycles[Opcodes.BCC], memory);
            Assert.That(cpu.PC, Is.EqualTo(0x8012));
        }

        [Test]
        public void JMP_Absolute_UpdatesProgramCounter()
        {
            cpu.PC = 0x8000;
            memory[0x8000] = (byte)Opcodes.JMP_ABS;
            memory[0x8001] = 0x34;
            memory[0x8002] = 0x12;

            cpu.Execute(Clock.OpcodeCycles[Opcodes.JMP_ABS], memory);

            Assert.That(cpu.PC, Is.EqualTo(0x1234));
        }

        [Test]
        public void JMP_Indirect_ReproducesPageBoundaryBug()
        {
            cpu.PC = 0x8000;
            memory[0x8000] = (byte)Opcodes.JMP_IND;
            memory[0x8001] = 0xFF;
            memory[0x8002] = 0x10; // Pointer at $10FF

            // Set up target addresses:
            memory[0x10FF] = 0x34; // Low byte
            memory[0x1000] = 0x12; // High byte (read from $1000 due to NMOS page wrap bug)
            memory[0x1100] = 0x56; // Would be read if no bug existed

            cpu.Execute(Clock.OpcodeCycles[Opcodes.JMP_IND], memory);

            // Replicated bug should fetch high byte from $1000 => target = 0x1234
            Assert.That(cpu.PC, Is.EqualTo(0x1234));
        }
    }
}
