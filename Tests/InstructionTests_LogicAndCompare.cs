using LA6502.CPU;
using LA6502.Types;
using NUnit.Framework;

namespace CPUTests
{
    [TestFixture]
    public class InstructionTests_LogicAndCompare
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
        public void AND_Immediate_ComputesBitwiseAnd()
        {
            cpu.A = 0b1100_1010;
            memory[0xFFFC] = (byte)Opcodes.AND_IM;
            memory[0xFFFD] = 0b1010_1111;

            cpu.Execute(Clock.OpcodeCycles[Opcodes.AND_IM], memory);

            Assert.That(cpu.A, Is.EqualTo(0b1000_1010));
            Assert.That(cpu.IsFlagSet(cpu.StatusFlags, ProcessorFlags.N), Is.True);
            Assert.That(cpu.IsFlagSet(cpu.StatusFlags, ProcessorFlags.Z), Is.False);
        }

        [Test]
        public void ORA_ZeroPage_ComputesBitwiseOr()
        {
            cpu.A = 0b0000_1100;
            memory[0xFFFC] = (byte)Opcodes.ORA_ZP;
            memory[0xFFFD] = 0x20;
            memory[0x0020] = 0b0011_0000;

            cpu.Execute(Clock.OpcodeCycles[Opcodes.ORA_ZP], memory);

            Assert.That(cpu.A, Is.EqualTo(0b0011_1100));
            Assert.That(cpu.IsFlagSet(cpu.StatusFlags, ProcessorFlags.Z), Is.False);
            Assert.That(cpu.IsFlagSet(cpu.StatusFlags, ProcessorFlags.N), Is.False);
        }

        [Test]
        public void EOR_Absolute_ComputesBitwiseXor()
        {
            cpu.A = 0xFF;
            memory[0xFFFC] = (byte)Opcodes.EOR_ABS;
            memory[0xFFFD] = 0x00;
            memory[0xFFFE] = 0x80;
            memory[0x8000] = 0xFF;

            cpu.Execute(Clock.OpcodeCycles[Opcodes.EOR_ABS], memory);

            Assert.That(cpu.A, Is.EqualTo(0x00));
            Assert.That(cpu.IsFlagSet(cpu.StatusFlags, ProcessorFlags.Z), Is.True);
            Assert.That(cpu.IsFlagSet(cpu.StatusFlags, ProcessorFlags.N), Is.False);
        }

        [Test]
        public void BIT_TestsMemoryBitsAndSetsFlags()
        {
            cpu.A = 0x0F;
            memory[0xFFFC] = (byte)Opcodes.BIT_ZP;
            memory[0xFFFD] = 0x40;
            memory[0x0040] = 0b1100_0000; // Bits 7 (N) and 6 (V) set, but A & M == 0

            cpu.Execute(Clock.OpcodeCycles[Opcodes.BIT_ZP], memory);

            Assert.That(cpu.IsFlagSet(cpu.StatusFlags, ProcessorFlags.Z), Is.True, "Z should be set when A & M == 0");
            Assert.That(cpu.IsFlagSet(cpu.StatusFlags, ProcessorFlags.V), Is.True, "V should match bit 6 of memory");
            Assert.That(cpu.IsFlagSet(cpu.StatusFlags, ProcessorFlags.N), Is.True, "N should match bit 7 of memory");
        }

        [Test]
        public void CMP_Equal_SetsCarryAndZero()
        {
            cpu.A = 0x50;
            memory[0xFFFC] = (byte)Opcodes.CMP_IM;
            memory[0xFFFD] = 0x50;

            cpu.Execute(Clock.OpcodeCycles[Opcodes.CMP_IM], memory);

            Assert.That(cpu.IsFlagSet(cpu.StatusFlags, ProcessorFlags.C), Is.True, "C set when A >= M");
            Assert.That(cpu.IsFlagSet(cpu.StatusFlags, ProcessorFlags.Z), Is.True, "Z set when A == M");
            Assert.That(cpu.IsFlagSet(cpu.StatusFlags, ProcessorFlags.N), Is.False);
        }

        [Test]
        public void CMP_LessThan_ClearsCarryAndSetsNegative()
        {
            cpu.A = 0x20;
            memory[0xFFFC] = (byte)Opcodes.CMP_IM;
            memory[0xFFFD] = 0x30;

            cpu.Execute(Clock.OpcodeCycles[Opcodes.CMP_IM], memory);

            Assert.That(cpu.IsFlagSet(cpu.StatusFlags, ProcessorFlags.C), Is.False, "C clear when A < M");
            Assert.That(cpu.IsFlagSet(cpu.StatusFlags, ProcessorFlags.Z), Is.False, "Z clear when A != M");
            Assert.That(cpu.IsFlagSet(cpu.StatusFlags, ProcessorFlags.N), Is.True, "N set because 0x20 - 0x30 has bit 7 set");
        }

        [Test]
        public void CPX_ComparesXRegister()
        {
            cpu.X = 0x80;
            memory[0xFFFC] = (byte)Opcodes.CPX_IM;
            memory[0xFFFD] = 0x10;

            cpu.Execute(Clock.OpcodeCycles[Opcodes.CPX_IM], memory);

            Assert.That(cpu.IsFlagSet(cpu.StatusFlags, ProcessorFlags.C), Is.True);
            Assert.That(cpu.IsFlagSet(cpu.StatusFlags, ProcessorFlags.Z), Is.False);
        }

        [Test]
        public void CPY_ComparesYRegister()
        {
            cpu.Y = 0x05;
            memory[0xFFFC] = (byte)Opcodes.CPY_IM;
            memory[0xFFFD] = 0x05;

            cpu.Execute(Clock.OpcodeCycles[Opcodes.CPY_IM], memory);

            Assert.That(cpu.IsFlagSet(cpu.StatusFlags, ProcessorFlags.C), Is.True);
            Assert.That(cpu.IsFlagSet(cpu.StatusFlags, ProcessorFlags.Z), Is.True);
        }
    }
}
