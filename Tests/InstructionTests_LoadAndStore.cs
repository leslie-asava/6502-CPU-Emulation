using LA6502.CPU;
using LA6502.Types;
using NUnit.Framework;

namespace CPUTests
{
    [TestFixture]
    public class InstructionTests_Load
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

        #region LDA Tests

        [Test]
        public void LDA_Immediate()
        {
            Opcodes opcode = Opcodes.LDA_IM;
            memory[0xFFFC] = (byte)opcode;
            memory[0xFFFD] = 0xFE;
            cpu.Execute(Clock.OpcodeCycles[opcode], memory);

            Assert.That(cpu.A, Is.EqualTo(0xFE), "Accumulator should be loaded with 0xFE.");
            Assert.That(cpu.IsFlagSet(cpu.StatusFlags, ProcessorFlags.Z), Is.False);
            Assert.That(cpu.IsFlagSet(cpu.StatusFlags, ProcessorFlags.N), Is.True);
        }

        [Test]
        public void LDA_ZeroPage()
        {
            Opcodes opcode = Opcodes.LDA_ZP;
            memory[0xFFFC] = (byte)opcode;
            memory[0xFFFD] = 0x42;
            memory[0x0042] = 0xFE;
            cpu.Execute(Clock.OpcodeCycles[opcode], memory);

            Assert.That(cpu.A, Is.EqualTo(0xFE), "Accumulator should be loaded with 0xFE.");
            Assert.That(cpu.IsFlagSet(cpu.StatusFlags, ProcessorFlags.Z), Is.False);
            Assert.That(cpu.IsFlagSet(cpu.StatusFlags, ProcessorFlags.N), Is.True);
        }

        [Test]
        public void LDA_ZeroPageX()
        {
            Opcodes opcode = Opcodes.LDA_ZP_X;
            memory[0xFFFC] = (byte)opcode;
            memory[0xFFFD] = 0x42;
            memory[0x0044] = 0xFE;
            cpu.X = 0x02;
            cpu.Execute(Clock.OpcodeCycles[opcode], memory);

            Assert.That(cpu.A, Is.EqualTo(0xFE), "Accumulator should be loaded with 0xFE.");
            Assert.That(cpu.IsFlagSet(cpu.StatusFlags, ProcessorFlags.Z), Is.False);
            Assert.That(cpu.IsFlagSet(cpu.StatusFlags, ProcessorFlags.N), Is.True);
        }

        [Test]
        public void LDA_Absolute()
        {
            Opcodes opcode = Opcodes.LDA_ABS;
            memory[0xFFFC] = (byte)opcode;
            memory[0xFFFD] = 0x00;
            memory[0xFFFE] = 0x80;
            memory[0x8000] = 0xFE;
            cpu.Execute(Clock.OpcodeCycles[opcode], memory);

            Assert.That(cpu.A, Is.EqualTo(0xFE), "Accumulator should be loaded with 0xFE.");
            Assert.That(cpu.IsFlagSet(cpu.StatusFlags, ProcessorFlags.Z), Is.False);
            Assert.That(cpu.IsFlagSet(cpu.StatusFlags, ProcessorFlags.N), Is.True);
        }

        [Test]
        public void LDA_AbsoluteX_NoPageBoundaryCross()
        {
            Opcodes opcode = Opcodes.LDA_ABS_X;
            memory[0xFFFC] = (byte)opcode;
            memory[0xFFFD] = 0xBB;
            memory[0xFFFE] = 0xAA;
            memory[0xAABC] = 0xFE;
            cpu.X = 0x01;
            cpu.Execute(Clock.OpcodeCycles[opcode], memory);

            Assert.That(cpu.A, Is.EqualTo(0xFE), "Accumulator should be loaded with 0xFE.");
            Assert.That(cpu.IsFlagSet(cpu.StatusFlags, ProcessorFlags.Z), Is.False);
            Assert.That(cpu.IsFlagSet(cpu.StatusFlags, ProcessorFlags.N), Is.True);
        }

        [Test]
        public void LDA_AbsoluteX_PageBoundaryCross()
        {
            Opcodes opcode = Opcodes.LDA_ABS_X;
            memory[0xFFFC] = (byte)opcode;
            memory[0xFFFD] = 0xFF;
            memory[0xFFFE] = 0xAA;
            memory[0xAB00] = 0xFE;
            cpu.X = 0x01;
            cpu.Execute(Clock.OpcodeCycles[opcode], memory);

            Assert.That(cpu.A, Is.EqualTo(0xFE), "Accumulator should be loaded with 0xFE.");
            Assert.That(cpu.IsFlagSet(cpu.StatusFlags, ProcessorFlags.Z), Is.False);
            Assert.That(cpu.IsFlagSet(cpu.StatusFlags, ProcessorFlags.N), Is.True);
        }

        [Test]
        public void LDA_AbsoluteY_NoPageBoundaryCross()
        {
            Opcodes opcode = Opcodes.LDA_ABS_Y;
            memory[0xFFFC] = (byte)opcode;
            memory[0xFFFD] = 0xBB;
            memory[0xFFFE] = 0xAA;
            memory[0xAABC] = 0xFE;
            cpu.Y = 0x01;
            cpu.Execute(Clock.OpcodeCycles[opcode], memory);

            Assert.That(cpu.A, Is.EqualTo(0xFE), "Accumulator should be loaded with 0xFE.");
            Assert.That(cpu.IsFlagSet(cpu.StatusFlags, ProcessorFlags.Z), Is.False);
            Assert.That(cpu.IsFlagSet(cpu.StatusFlags, ProcessorFlags.N), Is.True);
        }

        [Test]
        public void LDA_AbsoluteY_PageBoundaryCross()
        {
            Opcodes opcode = Opcodes.LDA_ABS_Y;
            memory[0xFFFC] = (byte)opcode;
            memory[0xFFFD] = 0xFF;
            memory[0xFFFE] = 0xAA;
            memory[0xAB00] = 0xFE;
            cpu.Y = 0x01;
            cpu.Execute(Clock.OpcodeCycles[opcode], memory);

            Assert.That(cpu.A, Is.EqualTo(0xFE), "Accumulator should be loaded with 0xFE.");
            Assert.That(cpu.IsFlagSet(cpu.StatusFlags, ProcessorFlags.Z), Is.False);
            Assert.That(cpu.IsFlagSet(cpu.StatusFlags, ProcessorFlags.N), Is.True);
        }

        [Test]
        public void LDA_IndirectX()
        {
            Opcodes opcode = Opcodes.LDA_IND_X;
            memory[0xFFFC] = (byte)opcode;
            memory[0xFFFD] = 0x42;
            memory[0x0044] = 0x00;
            memory[0x0045] = 0x80;
            memory[0x8000] = 0xFE;
            cpu.X = 0x02;
            cpu.Execute(Clock.OpcodeCycles[opcode], memory);

            Assert.That(cpu.A, Is.EqualTo(0xFE), "Accumulator should be loaded with 0xFE.");
            Assert.That(cpu.IsFlagSet(cpu.StatusFlags, ProcessorFlags.Z), Is.False);
            Assert.That(cpu.IsFlagSet(cpu.StatusFlags, ProcessorFlags.N), Is.True);
        }

        [Test]
        public void LDA_IndirectY_NoPageBoundaryCross()
        {
            Opcodes opcode = Opcodes.LDA_IND_Y;
            memory[0xFFFC] = (byte)opcode;
            memory[0xFFFD] = 0x42;
            memory[0x0042] = 0x00;
            memory[0x0043] = 0x80;
            memory[0x8001] = 0xFE;
            cpu.Y = 0x01;
            cpu.Execute(Clock.OpcodeCycles[opcode], memory);

            Assert.That(cpu.A, Is.EqualTo(0xFE), "Accumulator should be loaded with 0xFE.");
            Assert.That(cpu.IsFlagSet(cpu.StatusFlags, ProcessorFlags.Z), Is.False);
            Assert.That(cpu.IsFlagSet(cpu.StatusFlags, ProcessorFlags.N), Is.True);
        }

        [Test]
        public void LDA_IndirectY_PageBoundaryCross()
        {
            Opcodes opcode = Opcodes.LDA_IND_Y;
            memory[0xFFFC] = (byte)opcode;
            memory[0xFFFD] = 0x42;
            memory[0x0042] = 0xFF;
            memory[0x0043] = 0x80;
            memory[0x8100] = 0xFE;
            cpu.Y = 0x01;
            cpu.Execute(Clock.OpcodeCycles[opcode], memory);

            Assert.That(cpu.A, Is.EqualTo(0xFE), "Accumulator should be loaded with 0xFE.");
            Assert.That(cpu.IsFlagSet(cpu.StatusFlags, ProcessorFlags.Z), Is.False);
            Assert.That(cpu.IsFlagSet(cpu.StatusFlags, ProcessorFlags.N), Is.True);
        }

        #endregion

        #region LDX Tests

        [Test]
        public void LDX_Immediate()
        {
            Opcodes opcode = Opcodes.LDX_IM;
            memory[0xFFFC] = (byte)opcode;
            memory[0xFFFD] = 0xFE;
            cpu.Execute(Clock.OpcodeCycles[opcode], memory);

            Assert.That(cpu.X, Is.EqualTo(0xFE), "X register should be loaded with 0xFE.");
            Assert.That(cpu.IsFlagSet(cpu.StatusFlags, ProcessorFlags.Z), Is.False);
            Assert.That(cpu.IsFlagSet(cpu.StatusFlags, ProcessorFlags.N), Is.True);
        }

        [Test]
        public void LDX_ZeroPage()
        {
            Opcodes opcode = Opcodes.LDX_ZP;
            memory[0xFFFC] = (byte)opcode;
            memory[0xFFFD] = 0x42;
            memory[0x0042] = 0xFE;
            cpu.Execute(Clock.OpcodeCycles[opcode], memory);

            Assert.That(cpu.X, Is.EqualTo(0xFE), "X register should be loaded with 0xFE.");
            Assert.That(cpu.IsFlagSet(cpu.StatusFlags, ProcessorFlags.Z), Is.False);
            Assert.That(cpu.IsFlagSet(cpu.StatusFlags, ProcessorFlags.N), Is.True);
        }

        [Test]
        public void LDX_ZeroPageY()
        {
            Opcodes opcode = Opcodes.LDX_ZP_Y;
            memory[0xFFFC] = (byte)opcode;
            memory[0xFFFD] = 0x42;
            memory[0x0043] = 0xFE;
            cpu.Y = 0x01;
            cpu.Execute(Clock.OpcodeCycles[opcode], memory);

            Assert.That(cpu.X, Is.EqualTo(0xFE), "X register should be loaded with 0xFE.");
            Assert.That(cpu.IsFlagSet(cpu.StatusFlags, ProcessorFlags.Z), Is.False);
            Assert.That(cpu.IsFlagSet(cpu.StatusFlags, ProcessorFlags.N), Is.True);
        }

        [Test]
        public void LDX_Absolute()
        {
            Opcodes opcode = Opcodes.LDX_ABS;
            memory[0xFFFC] = (byte)opcode;
            memory[0xFFFD] = 0x00;
            memory[0xFFFE] = 0x80;
            memory[0x8000] = 0xFE;
            cpu.Execute(Clock.OpcodeCycles[opcode], memory);

            Assert.That(cpu.X, Is.EqualTo(0xFE), "X register should be loaded with 0xFE.");
            Assert.That(cpu.IsFlagSet(cpu.StatusFlags, ProcessorFlags.Z), Is.False);
            Assert.That(cpu.IsFlagSet(cpu.StatusFlags, ProcessorFlags.N), Is.True);
        }

        [Test]
        public void LDX_AbsoluteY_NoPageBoundaryCross()
        {
            Opcodes opcode = Opcodes.LDX_ABS_Y;
            memory[0xFFFC] = (byte)opcode;
            memory[0xFFFD] = 0xBB;
            memory[0xFFFE] = 0xAA;
            memory[0xAABC] = 0xFE;
            cpu.Y = 0x01;
            cpu.Execute(Clock.OpcodeCycles[opcode], memory);

            Assert.That(cpu.X, Is.EqualTo(0xFE), "X register should be loaded with 0xFE.");
            Assert.That(cpu.IsFlagSet(cpu.StatusFlags, ProcessorFlags.Z), Is.False);
            Assert.That(cpu.IsFlagSet(cpu.StatusFlags, ProcessorFlags.N), Is.True);
        }

        [Test]
        public void LDX_AbsoluteY_PageBoundaryCross()
        {
            Opcodes opcode = Opcodes.LDX_ABS_Y;
            memory[0xFFFC] = (byte)opcode;
            memory[0xFFFD] = 0xFF;
            memory[0xFFFE] = 0xAA;
            memory[0xAB00] = 0xFE;
            cpu.Y = 0x01;
            cpu.Execute(Clock.OpcodeCycles[opcode], memory);

            Assert.That(cpu.X, Is.EqualTo(0xFE), "X register should be loaded with 0xFE.");
            Assert.That(cpu.IsFlagSet(cpu.StatusFlags, ProcessorFlags.Z), Is.False);
            Assert.That(cpu.IsFlagSet(cpu.StatusFlags, ProcessorFlags.N), Is.True);
        }

        #endregion

        #region LDY Tests

        [Test]
        public void LDY_Immediate()
        {
            Opcodes opcode = Opcodes.LDY_IM;
            memory[0xFFFC] = (byte)opcode;
            memory[0xFFFD] = 0xFE;
            cpu.Execute(Clock.OpcodeCycles[opcode], memory);

            Assert.That(cpu.Y, Is.EqualTo(0xFE), "Y register should be loaded with 0xFE.");
            Assert.That(cpu.IsFlagSet(cpu.StatusFlags, ProcessorFlags.Z), Is.False);
            Assert.That(cpu.IsFlagSet(cpu.StatusFlags, ProcessorFlags.N), Is.True);
        }

        [Test]
        public void LDY_ZeroPage()
        {
            Opcodes opcode = Opcodes.LDY_ZP;
            memory[0xFFFC] = (byte)opcode;
            memory[0xFFFD] = 0x42;
            memory[0x0042] = 0xFE;
            cpu.Execute(Clock.OpcodeCycles[opcode], memory);

            Assert.That(cpu.Y, Is.EqualTo(0xFE), "Y register should be loaded with 0xFE.");
            Assert.That(cpu.IsFlagSet(cpu.StatusFlags, ProcessorFlags.Z), Is.False);
            Assert.That(cpu.IsFlagSet(cpu.StatusFlags, ProcessorFlags.N), Is.True);
        }

        [Test]
        public void LDY_ZeroPageX()
        {
            Opcodes opcode = Opcodes.LDY_ZP_X;
            memory[0xFFFC] = (byte)opcode;
            memory[0xFFFD] = 0x42;
            memory[0x0043] = 0xFE;
            cpu.X = 0x01;
            cpu.Execute(Clock.OpcodeCycles[opcode], memory);

            Assert.That(cpu.Y, Is.EqualTo(0xFE), "Y register should be loaded with 0xFE.");
            Assert.That(cpu.IsFlagSet(cpu.StatusFlags, ProcessorFlags.Z), Is.False);
            Assert.That(cpu.IsFlagSet(cpu.StatusFlags, ProcessorFlags.N), Is.True);
        }

        [Test]
        public void LDY_Absolute()
        {
            Opcodes opcode = Opcodes.LDY_ABS;
            memory[0xFFFC] = (byte)opcode;
            memory[0xFFFD] = 0x00;
            memory[0xFFFE] = 0x80;
            memory[0x8000] = 0xFE;
            cpu.Execute(Clock.OpcodeCycles[opcode], memory);

            Assert.That(cpu.Y, Is.EqualTo(0xFE), "Y register should be loaded with 0xFE.");
            Assert.That(cpu.IsFlagSet(cpu.StatusFlags, ProcessorFlags.Z), Is.False);
            Assert.That(cpu.IsFlagSet(cpu.StatusFlags, ProcessorFlags.N), Is.True);
        }

        [Test]
        public void LDY_AbsoluteX_NoPageBoundaryCross()
        {
            Opcodes opcode = Opcodes.LDY_ABS_X;
            memory[0xFFFC] = (byte)opcode;
            memory[0xFFFD] = 0xBB;
            memory[0xFFFE] = 0xAA;
            memory[0xAABC] = 0xFE;
            cpu.X = 0x01;
            cpu.Execute(Clock.OpcodeCycles[opcode], memory);

            Assert.That(cpu.Y, Is.EqualTo(0xFE), "Y register should be loaded with 0xFE.");
            Assert.That(cpu.IsFlagSet(cpu.StatusFlags, ProcessorFlags.Z), Is.False);
            Assert.That(cpu.IsFlagSet(cpu.StatusFlags, ProcessorFlags.N), Is.True);
        }

        [Test]
        public void LDY_AbsoluteX_PageBoundaryCross()
        {
            Opcodes opcode = Opcodes.LDY_ABS_X;
            memory[0xFFFC] = (byte)opcode;
            memory[0xFFFD] = 0xFF;
            memory[0xFFFE] = 0xAA;
            memory[0xAB00] = 0xFE;
            cpu.X = 0x01;
            cpu.Execute(Clock.OpcodeCycles[opcode], memory);

            Assert.That(cpu.Y, Is.EqualTo(0xFE), "Y register should be loaded with 0xFE.");
            Assert.That(cpu.IsFlagSet(cpu.StatusFlags, ProcessorFlags.Z), Is.False);
            Assert.That(cpu.IsFlagSet(cpu.StatusFlags, ProcessorFlags.N), Is.True);
        }

        #endregion
    }

    [TestFixture]
    public class InstructionTests_Store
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

        #region STA Tests

        [Test]
        public void STA_ZeroPage()
        {
            Opcodes opcode = Opcodes.STA_ZP;
            memory[0xFFFC] = (byte)opcode;
            memory[0xFFFD] = 0x42;
            cpu.A = 0xFE;
            cpu.Execute(Clock.OpcodeCycles[opcode], memory);

            Assert.That(memory[0x0042], Is.EqualTo(0xFE), "Memory at 0x0042 should be loaded with 0xFE.");
        }

        [Test]
        public void STA_ZeroPageX()
        {
            Opcodes opcode = Opcodes.STA_ZP_X;
            memory[0xFFFC] = (byte)opcode;
            memory[0xFFFD] = 0x42;
            cpu.X = 0x01;
            cpu.A = 0xFE;
            cpu.Execute(Clock.OpcodeCycles[opcode], memory);

            Assert.That(memory[0x0043], Is.EqualTo(0xFE), "Memory at 0x0043 should be loaded with 0xFE.");
        }

        [Test]
        public void STA_Absolute()
        {
            Opcodes opcode = Opcodes.STA_ABS;
            memory[0xFFFC] = (byte)opcode;
            memory[0xFFFD] = 0x00;
            memory[0xFFFE] = 0x80;
            cpu.A = 0xFE;
            cpu.Execute(Clock.OpcodeCycles[opcode], memory);

            Assert.That(memory[0x8000], Is.EqualTo(0xFE), "Memory at 0x8000 should be loaded with 0xFE.");
        }

        [Test]
        public void STA_AbsoluteX()
        {
            Opcodes opcode = Opcodes.STA_ABS_X;
            memory[0xFFFC] = (byte)opcode;
            memory[0xFFFD] = 0x00;
            memory[0xFFFE] = 0x80;
            cpu.X = 0x01;
            cpu.A = 0xFE;
            cpu.Execute(Clock.OpcodeCycles[opcode], memory);

            Assert.That(memory[0x8001], Is.EqualTo(0xFE), "Memory at 0x8001 should be loaded with 0xFE.");
        }

        [Test]
        public void STA_AbsoluteY()
        {
            Opcodes opcode = Opcodes.STA_ABS_Y;
            memory[0xFFFC] = (byte)opcode;
            memory[0xFFFD] = 0x00;
            memory[0xFFFE] = 0x80;
            cpu.Y = 0x01;
            cpu.A = 0xFE;
            cpu.Execute(Clock.OpcodeCycles[opcode], memory);

            Assert.That(memory[0x8001], Is.EqualTo(0xFE), "Memory at 0x8001 should be loaded with 0xFE.");
        }

        [Test]
        public void STA_IndirectX()
        {
            Opcodes opcode = Opcodes.STA_IND_X;
            memory[0xFFFC] = (byte)opcode;
            memory[0xFFFD] = 0x42;
            memory[0x0043] = 0x00;
            memory[0x0044] = 0x80;
            cpu.X = 0x01;
            cpu.A = 0xFE;
            cpu.Execute(Clock.OpcodeCycles[opcode], memory);

            Assert.That(memory[0x8000], Is.EqualTo(0xFE), "Memory at 0x8000 should be loaded with 0xFE.");
        }

        [Test]
        public void STA_IndirectY()
        {
            Opcodes opcode = Opcodes.STA_IND_Y;
            memory[0xFFFC] = (byte)opcode;
            memory[0xFFFD] = 0x42;
            memory[0x0042] = 0x00;
            memory[0x0043] = 0x80;
            cpu.Y = 0x01;
            cpu.A = 0xFE;
            cpu.Execute(Clock.OpcodeCycles[opcode], memory);

            Assert.That(memory[0x8001], Is.EqualTo(0xFE), "Memory at 0x8001 should be loaded with 0xFE.");
        }

        #endregion

        #region STX Tests

        [Test]
        public void STX_ZeroPage()
        {
            Opcodes opcode = Opcodes.STX_ZP;
            memory[0xFFFC] = (byte)opcode;
            memory[0xFFFD] = 0x42;
            cpu.X = 0xFE;
            cpu.Execute(Clock.OpcodeCycles[opcode], memory);

            Assert.That(memory[0x0042], Is.EqualTo(0xFE), "X register should be stored in memory address 0x0042.");
        }

        [Test]
        public void STX_ZeroPageY()
        {
            Opcodes opcode = Opcodes.STX_ZP_Y;
            memory[0xFFFC] = (byte)opcode;
            memory[0xFFFD] = 0x42;
            cpu.Y = 0x05;
            cpu.X = 0xFE;
            cpu.Execute(Clock.OpcodeCycles[opcode], memory);

            Assert.That(memory[0x0047], Is.EqualTo(0xFE), "X register should be stored in memory address 0x0047.");
        }

        [Test]
        public void STX_Absolute()
        {
            Opcodes opcode = Opcodes.STX_ABS;
            memory[0xFFFC] = (byte)opcode;
            memory[0xFFFD] = 0xBB;
            memory[0xFFFE] = 0xAA;
            cpu.X = 0xFE;
            cpu.Execute(Clock.OpcodeCycles[opcode], memory);

            Assert.That(memory[0xAABB], Is.EqualTo(0xFE), "X register should be stored in memory address 0xAABB.");
        }

        #endregion

        #region STY Tests

        [Test]
        public void STY_ZeroPage()
        {
            Opcodes opcode = Opcodes.STY_ZP;
            memory[0xFFFC] = (byte)opcode;
            memory[0xFFFD] = 0x42;
            cpu.Y = 0xFE;
            cpu.Execute(Clock.OpcodeCycles[opcode], memory);

            Assert.That(memory[0x0042], Is.EqualTo(0xFE), "Y register should be stored in memory address 0x0042.");
        }

        [Test]
        public void STY_ZeroPageX()
        {
            Opcodes opcode = Opcodes.STY_ZP_X;
            memory[0xFFFC] = (byte)opcode;
            memory[0xFFFD] = 0x42;
            cpu.X = 0x05;
            cpu.Y = 0xFE;
            cpu.Execute(Clock.OpcodeCycles[opcode], memory);

            Assert.That(memory[0x0047], Is.EqualTo(0xFE), "Y register should be stored in memory address 0x0047.");
        }

        [Test]
        public void STY_Absolute()
        {
            Opcodes opcode = Opcodes.STY_ABS;
            memory[0xFFFC] = (byte)opcode;
            memory[0xFFFD] = 0xBB;
            memory[0xFFFE] = 0xAA;
            cpu.Y = 0xFE;
            cpu.Execute(Clock.OpcodeCycles[opcode], memory);

            Assert.That(memory[0xAABB], Is.EqualTo(0xFE), "Y register should be stored in memory address 0xAABB.");
        }

        #endregion
    }
}
