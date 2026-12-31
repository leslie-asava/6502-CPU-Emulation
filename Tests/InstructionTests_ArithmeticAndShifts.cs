using LA6502.CPU;
using LA6502.Types;
using NUnit.Framework;

namespace CPUTests
{
    [TestFixture]
    public class InstructionTests_ArithmeticAndShifts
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
        public void ADC_Immediate_AddsWithCarryAndSetsOverflow()
        {
            cpu.A = 0x50; // +80
            cpu.ClearFlag(ProcessorFlags.C);
            memory[0xFFFC] = (byte)Opcodes.ADC_IM;
            memory[0xFFFD] = 0x50; // +80

            cpu.Execute(Clock.OpcodeCycles[Opcodes.ADC_IM], memory);

            // 80 + 80 = 160 (0xA0, which is -96 in signed 8-bit => signed overflow)
            Assert.That(cpu.A, Is.EqualTo(0xA0));
            Assert.That(cpu.IsFlagSet(cpu.StatusFlags, ProcessorFlags.V), Is.True, "Overflow flag should be set");
            Assert.That(cpu.IsFlagSet(cpu.StatusFlags, ProcessorFlags.N), Is.True);
            Assert.That(cpu.IsFlagSet(cpu.StatusFlags, ProcessorFlags.C), Is.False);
        }

        [Test]
        public void ADC_GeneratesCarryOut()
        {
            cpu.A = 0xFF;
            cpu.SetFlag(ProcessorFlags.C);
            memory[0xFFFC] = (byte)Opcodes.ADC_IM;
            memory[0xFFFD] = 0x01;

            cpu.Execute(Clock.OpcodeCycles[Opcodes.ADC_IM], memory);

            // 0xFF + 0x01 + 1 = 0x101 => A = 0x01, Carry = 1
            Assert.That(cpu.A, Is.EqualTo(0x01));
            Assert.That(cpu.IsFlagSet(cpu.StatusFlags, ProcessorFlags.C), Is.True);
            Assert.That(cpu.IsFlagSet(cpu.StatusFlags, ProcessorFlags.Z), Is.False);
        }

        [Test]
        public void SBC_Immediate_SubtractsWithCarry()
        {
            cpu.A = 0x50;
            cpu.SetFlag(ProcessorFlags.C); // Carry = 1 means no borrow
            memory[0xFFFC] = (byte)Opcodes.SBC_IM;
            memory[0xFFFD] = 0x20;

            cpu.Execute(Clock.OpcodeCycles[Opcodes.SBC_IM], memory);

            Assert.That(cpu.A, Is.EqualTo(0x30));
            Assert.That(cpu.IsFlagSet(cpu.StatusFlags, ProcessorFlags.C), Is.True, "Carry set because no borrow");
            Assert.That(cpu.IsFlagSet(cpu.StatusFlags, ProcessorFlags.Z), Is.False);
            Assert.That(cpu.IsFlagSet(cpu.StatusFlags, ProcessorFlags.V), Is.False);
        }

        [Test]
        public void INC_IncrementsMemoryValue()
        {
            memory[0x0040] = 0x10;
            memory[0xFFFC] = (byte)Opcodes.INC_ZP;
            memory[0xFFFD] = 0x40;

            cpu.Execute(Clock.OpcodeCycles[Opcodes.INC_ZP], memory);

            Assert.That(memory[0x0040], Is.EqualTo(0x11));
            Assert.That(cpu.IsFlagSet(cpu.StatusFlags, ProcessorFlags.Z), Is.False);
        }

        [Test]
        public void DEC_DecrementsMemoryValue()
        {
            memory[0x0040] = 0x01;
            memory[0xFFFC] = (byte)Opcodes.DEC_ZP;
            memory[0xFFFD] = 0x40;

            cpu.Execute(Clock.OpcodeCycles[Opcodes.DEC_ZP], memory);

            Assert.That(memory[0x0040], Is.EqualTo(0x00));
            Assert.That(cpu.IsFlagSet(cpu.StatusFlags, ProcessorFlags.Z), Is.True);
        }

        [Test]
        public void ASL_Accumulator_ShiftsLeftAndSetsCarry()
        {
            cpu.A = 0b1000_0001;
            memory[0xFFFC] = (byte)Opcodes.ASL_ACC;

            cpu.Execute(Clock.OpcodeCycles[Opcodes.ASL_ACC], memory);

            Assert.That(cpu.A, Is.EqualTo(0b0000_0010));
            Assert.That(cpu.IsFlagSet(cpu.StatusFlags, ProcessorFlags.C), Is.True);
        }

        [Test]
        public void LSR_Accumulator_ShiftsRightAndSetsCarry()
        {
            cpu.A = 0b0000_0011;
            memory[0xFFFC] = (byte)Opcodes.LSR_ACC;

            cpu.Execute(Clock.OpcodeCycles[Opcodes.LSR_ACC], memory);

            Assert.That(cpu.A, Is.EqualTo(0b0000_0001));
            Assert.That(cpu.IsFlagSet(cpu.StatusFlags, ProcessorFlags.C), Is.True);
        }

        [Test]
        public void ROL_Accumulator_RotatesLeftThroughCarry()
        {
            cpu.A = 0b1000_0000;
            cpu.SetFlag(ProcessorFlags.C);
            memory[0xFFFC] = (byte)Opcodes.ROL_ACC;

            cpu.Execute(Clock.OpcodeCycles[Opcodes.ROL_ACC], memory);

            // Shifted left: bit 7 goes to C (C = 1), old C goes to bit 0 => A = 0x01
            Assert.That(cpu.A, Is.EqualTo(0x01));
            Assert.That(cpu.IsFlagSet(cpu.StatusFlags, ProcessorFlags.C), Is.True);
        }

        [Test]
        public void ROR_Accumulator_RotatesRightThroughCarry()
        {
            cpu.A = 0b0000_0001;
            cpu.SetFlag(ProcessorFlags.C);
            memory[0xFFFC] = (byte)Opcodes.ROR_ACC;

            cpu.Execute(Clock.OpcodeCycles[Opcodes.ROR_ACC], memory);

            // Shifted right: bit 0 goes to C (C = 1), old C goes to bit 7 => A = 0x80
            Assert.That(cpu.A, Is.EqualTo(0x80));
            Assert.That(cpu.IsFlagSet(cpu.StatusFlags, ProcessorFlags.C), Is.True);
            Assert.That(cpu.IsFlagSet(cpu.StatusFlags, ProcessorFlags.N), Is.True);
        }

        [Test]
        public void JSR_and_RTS_SubroutineExecution()
        {
            // At 0x8000: JSR $9000
            cpu.PC = 0x8000;
            memory[0x8000] = (byte)Opcodes.JSR;
            memory[0x8001] = 0x00;
            memory[0x8002] = 0x90;

            // At 0x9000: RTS
            memory[0x9000] = (byte)Opcodes.RTS;

            // Execute JSR
            cpu.Execute(Clock.OpcodeCycles[Opcodes.JSR], memory);
            Assert.That(cpu.PC, Is.EqualTo(0x9000), "PC should now be at target address 0x9000");

            // Execute RTS
            cpu.Execute(Clock.OpcodeCycles[Opcodes.RTS], memory);
            Assert.That(cpu.PC, Is.EqualTo(0x8003), "PC should return to instruction immediately after JSR");
        }
    }
}
