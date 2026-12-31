using LA6502.CPU;
using LA6502.Types;
using NUnit.Framework;

namespace CPUTests
{
    [TestFixture]
    public class InstructionTests_FlagsAndCounters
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
        public void CLC_ClearsCarryFlag()
        {
            cpu.SetFlag(ProcessorFlags.C);
            memory[0xFFFC] = (byte)Opcodes.CLC;

            cpu.Execute(Clock.OpcodeCycles[Opcodes.CLC], memory);

            Assert.That(cpu.IsFlagSet(cpu.StatusFlags, ProcessorFlags.C), Is.False);
        }

        [Test]
        public void SEC_SetsCarryFlag()
        {
            cpu.ClearFlag(ProcessorFlags.C);
            memory[0xFFFC] = (byte)Opcodes.SEC;

            cpu.Execute(Clock.OpcodeCycles[Opcodes.SEC], memory);

            Assert.That(cpu.IsFlagSet(cpu.StatusFlags, ProcessorFlags.C), Is.True);
        }

        [Test]
        public void CLI_ClearsInterruptDisableFlag()
        {
            cpu.SetFlag(ProcessorFlags.I);
            memory[0xFFFC] = (byte)Opcodes.CLI;

            cpu.Execute(Clock.OpcodeCycles[Opcodes.CLI], memory);

            Assert.That(cpu.IsFlagSet(cpu.StatusFlags, ProcessorFlags.I), Is.False);
        }

        [Test]
        public void SEI_SetsInterruptDisableFlag()
        {
            cpu.ClearFlag(ProcessorFlags.I);
            memory[0xFFFC] = (byte)Opcodes.SEI;

            cpu.Execute(Clock.OpcodeCycles[Opcodes.SEI], memory);

            Assert.That(cpu.IsFlagSet(cpu.StatusFlags, ProcessorFlags.I), Is.True);
        }

        [Test]
        public void CLV_ClearsOverflowFlag()
        {
            cpu.SetFlag(ProcessorFlags.V);
            memory[0xFFFC] = (byte)Opcodes.CLV;

            cpu.Execute(Clock.OpcodeCycles[Opcodes.CLV], memory);

            Assert.That(cpu.IsFlagSet(cpu.StatusFlags, ProcessorFlags.V), Is.False);
        }

        [Test]
        public void CLD_ClearsDecimalFlag()
        {
            cpu.SetFlag(ProcessorFlags.D);
            memory[0xFFFC] = (byte)Opcodes.CLD;

            cpu.Execute(Clock.OpcodeCycles[Opcodes.CLD], memory);

            Assert.That(cpu.IsFlagSet(cpu.StatusFlags, ProcessorFlags.D), Is.False);
        }

        [Test]
        public void SED_SetsDecimalFlag()
        {
            cpu.ClearFlag(ProcessorFlags.D);
            memory[0xFFFC] = (byte)Opcodes.SED;

            cpu.Execute(Clock.OpcodeCycles[Opcodes.SED], memory);

            Assert.That(cpu.IsFlagSet(cpu.StatusFlags, ProcessorFlags.D), Is.True);
        }

        [Test]
        public void NOP_ConsumesCyclesWithoutAlteringState()
        {
            cpu.A = 0x42;
            byte flagsBefore = cpu.StatusFlags;
            memory[0xFFFC] = (byte)Opcodes.NOP;

            cpu.Execute(Clock.OpcodeCycles[Opcodes.NOP], memory);

            Assert.That(cpu.A, Is.EqualTo(0x42));
            Assert.That(cpu.StatusFlags, Is.EqualTo(flagsBefore));
            Assert.That(cpu.PC, Is.EqualTo(0xFFFD));
        }

        [Test]
        public void INX_IncrementsXAndSetsZeroFlag()
        {
            cpu.X = 0xFF;
            memory[0xFFFC] = (byte)Opcodes.INX;

            cpu.Execute(Clock.OpcodeCycles[Opcodes.INX], memory);

            Assert.That(cpu.X, Is.EqualTo(0x00));
            Assert.That(cpu.IsFlagSet(cpu.StatusFlags, ProcessorFlags.Z), Is.True);
            Assert.That(cpu.IsFlagSet(cpu.StatusFlags, ProcessorFlags.N), Is.False);
        }

        [Test]
        public void DEX_DecrementsXAndSetsNegativeFlag()
        {
            cpu.X = 0x00;
            memory[0xFFFC] = (byte)Opcodes.DEX;

            cpu.Execute(Clock.OpcodeCycles[Opcodes.DEX], memory);

            Assert.That(cpu.X, Is.EqualTo(0xFF));
            Assert.That(cpu.IsFlagSet(cpu.StatusFlags, ProcessorFlags.N), Is.True);
            Assert.That(cpu.IsFlagSet(cpu.StatusFlags, ProcessorFlags.Z), Is.False);
        }

        [Test]
        public void INY_IncrementsY()
        {
            cpu.Y = 0x0A;
            memory[0xFFFC] = (byte)Opcodes.INY;

            cpu.Execute(Clock.OpcodeCycles[Opcodes.INY], memory);

            Assert.That(cpu.Y, Is.EqualTo(0x0B));
            Assert.That(cpu.IsFlagSet(cpu.StatusFlags, ProcessorFlags.Z), Is.False);
            Assert.That(cpu.IsFlagSet(cpu.StatusFlags, ProcessorFlags.N), Is.False);
        }

        [Test]
        public void DEY_DecrementsY()
        {
            cpu.Y = 0x01;
            memory[0xFFFC] = (byte)Opcodes.DEY;

            cpu.Execute(Clock.OpcodeCycles[Opcodes.DEY], memory);

            Assert.That(cpu.Y, Is.EqualTo(0x00));
            Assert.That(cpu.IsFlagSet(cpu.StatusFlags, ProcessorFlags.Z), Is.True);
        }
    }
}
