using LA6502.CPU;
using LA6502.Types;

using Word = ushort;

namespace CPUTests
{
    public class InstructionAccuracyTests
    {
        [Test]
        public void Reset_LoadsVectorAndPreservesMemory()
        {
            Memory memory = new Memory();
            CPU cpu = new CPU();
            memory[0xFFFC] = 0x34;
            memory[0xFFFD] = 0x12;
            memory[0x2000] = 0xA5;

            cpu.Reset(memory);

            Assert.That(cpu.PC, Is.EqualTo(0x1234));
            Assert.That(memory[0x2000], Is.EqualTo(0xA5));
            Assert.That(cpu.IsFlagSet(cpu.StatusFlags, ProcessorFlags.I), Is.True);
        }

        [Test]
        public void FlagHelpersMutateStatusAndInspectProvidedRegister()
        {
            CPU cpu = new CPU();
            cpu.StatusFlags = 0;

            cpu.SetFlag(ProcessorFlags.C);
            Assert.That(cpu.StatusFlags, Is.EqualTo(1));
            Assert.That(cpu.IsBitSet(0x80, 7), Is.True);
            Assert.That(cpu.IsBitSet(0x00, 7), Is.False);

            cpu.ClearFlag(ProcessorFlags.C);
            Assert.That(cpu.StatusFlags, Is.EqualTo(0));
        }

        [Test]
        public void LdaClearsStaleZeroAndNegativeFlags()
        {
            Memory memory = new Memory();
            CPU cpu = new CPU();
            memory[0xFFFC] = 0x00;
            memory[0xFFFD] = 0x80;
            cpu.Reset(memory);
            memory[0x8000] = (byte)Opcodes.LDA_IM;
            memory[0x8001] = 0x01;
            cpu.StatusFlags |= (byte)((1 << (int)ProcessorFlags.C) |
                                      (1 << (int)ProcessorFlags.Z) |
                                      (1 << (int)ProcessorFlags.N));

            cpu.Execute(Clock.OpcodeCycles[Opcodes.LDA_IM], memory);

            Assert.That(cpu.IsFlagSet(cpu.StatusFlags, ProcessorFlags.C), Is.True);
            Assert.That(cpu.IsFlagSet(cpu.StatusFlags, ProcessorFlags.Z), Is.False);
            Assert.That(cpu.IsFlagSet(cpu.StatusFlags, ProcessorFlags.N), Is.False);
        }

        [Test]
        public void IndirectXPointerWrapsWithinZeroPage()
        {
            Memory memory = new Memory();
            CPU cpu = new CPU();
            cpu.PC = 0x0200;
            cpu.X = 1;
            memory[0x0200] = 0xFE;
            memory[0x00FF] = 0x34;
            memory[0x0000] = 0x12;
            memory[0x0100] = 0x56;
            uint cycles = 6;

            Word address = cpu.AddressIndirectX(ref cycles, memory);

            Assert.That(address, Is.EqualTo(0x1234));
        }

        [Test]
        public void IndirectYPointerWrapsWithinZeroPage()
        {
            Memory memory = new Memory();
            CPU cpu = new CPU();
            cpu.PC = 0x0200;
            memory[0x0200] = 0xFF;
            memory[0x00FF] = 0x34;
            memory[0x0000] = 0x12;
            memory[0x0100] = 0x56;
            uint cycles = 5;

            Word address = cpu.AddressIndirectY(ref cycles, memory);

            Assert.That(address, Is.EqualTo(0x1234));
        }

        [Test]
        public void TyaSetsFlagsFromTransferredValueAndTxsPreservesFlags()
        {
            Memory memory = new Memory();
            CPU cpu = new CPU();
            memory[0xFFFC] = 0x00;
            memory[0xFFFD] = 0x80;
            cpu.Reset(memory);
            memory[0x8000] = (byte)Opcodes.TYA;
            cpu.X = 0x80;
            cpu.Y = 0;

            cpu.Execute(Clock.OpcodeCycles[Opcodes.TYA], memory);

            Assert.That(cpu.A, Is.Zero);
            Assert.That(cpu.IsFlagSet(cpu.StatusFlags, ProcessorFlags.Z), Is.True);
            Assert.That(cpu.IsFlagSet(cpu.StatusFlags, ProcessorFlags.N), Is.False);

            cpu.PC = 0x8000;
            memory[0x8000] = (byte)Opcodes.TXS;
            cpu.X = 0x42;
            cpu.StatusFlags = 0xC3;

            cpu.Execute(Clock.OpcodeCycles[Opcodes.TXS], memory);

            Assert.That(cpu.SP, Is.EqualTo(0x42));
            Assert.That(cpu.StatusFlags, Is.EqualTo(0xC3));
        }
    }
}
