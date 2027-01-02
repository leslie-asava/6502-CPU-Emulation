using LA6502.Types;

using Word = ushort;
using uint32 = uint;

namespace LA6502.CPU
{
    // Interface representing the 6502 system bus
    public interface IBus
    {
        byte Read(Word address);
        void Write(Word address, byte data);
    }

    // Emulate 6502 CPU registers and functioning
    public class CPU
    {
        public Word PC;            // 16-bit Program Counter register
        public byte SP;            // 8-bit Stack Pointer register
        public byte A;             // 8-bit Accumulator register
        public byte X;             // 8-bit Index register X
        public byte Y;             // 8-bit Index register Y
        public byte StatusFlags;   // 8-bit Processor Status register
        public IBus? Bus;          // System bus reference
        public ulong TotalCycles;  // Total elapsed clock cycles
        private bool irqLineAsserted;
        private bool nmiPending;

        // Reset the CPU e.g when powered on
        public void Reset(IBus memory)
        {
            Bus = memory;
            byte resetLow = memory.Read(0xFFFC);
            byte resetHigh = memory.Read(0xFFFD);
            PC = (Word)(resetHigh << 8 | resetLow);
            SP = 0xFF;
            A = 0x00;
            X = 0x00;
            Y = 0x00;
            StatusFlags = (byte)(1 << (int)ProcessorFlags.I);
            TotalCycles = 0;
            irqLineAsserted = false;
            nmiPending = false;
        }

        // Assert or release the level-sensitive hardware IRQ line.
        public void SetIRQLine(bool asserted)
        {
            irqLineAsserted = asserted;
        }

        // Request a non-maskable interrupt. Repeated requests coalesce until serviced.
        public void RequestNMI()
        {
            nmiPending = true;
        }

        // Request an additional clock cycle e.g., when the Page Boundary is crossed
        public void RequestCycle(ref uint32 cycles)
        {
            cycles++;
        }

        // Use clock cycle
        public void CycleTick(ref uint32 cycles)
        {
            if (cycles > 0)
            {
                cycles--;
            }
            TotalCycles++;
        }

        // Check if a Processor Status flag is set
        public bool IsFlagSet(byte StatusFlags, ProcessorFlags bitPosition)
        {
            return (StatusFlags & 1 << (int)bitPosition) != 0;
        }

        // Check if a bit in a register is set
        public bool IsBitSet(byte Register, int bitPosition)
        {
            return (Register & 1 << bitPosition) != 0;
        }

        // Set a Processor Status flag
        public void SetFlag(ProcessorFlags bitPosition)
        {
            StatusFlags |= (byte)(1 << (int)bitPosition);
        }

        // Clear a Processor Status flag
        public void ClearFlag(ProcessorFlags bitPosition)
        {
            StatusFlags &= (byte)~(1 << (int)bitPosition);
        }

        // Toggle a Processor Status flag
        public void ToggleFlag(ProcessorFlags bitPosition)
        {
            StatusFlags ^= (byte)(1 << (int)bitPosition);
        }

        // Set Processor Status flags that are common for all addressing modes of an Instructions
        void SetStatus(Instructions instruction)
        {
            switch (instruction)
            {
                case Instructions.LDA:
                    {
                        
                    }
                    break;
            }
        }

        // Set the Zero and Negative flags appropriately
        void SetZeroAndNegativeFlags(Byte register)
        {
            ClearFlag(ProcessorFlags.Z);
            ClearFlag(ProcessorFlags.N);

            if (register == 0)
            {
                SetFlag(ProcessorFlags.Z);
            }

            if (IsBitSet(register, 7))
            {
                SetFlag(ProcessorFlags.N);
            }
        }

        // Set flags for comparison instructions
        void SetCompareFlags(byte register, byte operand)
        {
            if (register >= operand)
            {
                SetFlag(ProcessorFlags.C);
            }
            else
            {
                ClearFlag(ProcessorFlags.C);
            }

            if (register == operand)
            {
                SetFlag(ProcessorFlags.Z);
            }
            else
            {
                ClearFlag(ProcessorFlags.Z);
            }

            if (IsBitSet((byte)(register - operand), 7))
            {
                SetFlag(ProcessorFlags.N);
            }
            else
            {
                ClearFlag(ProcessorFlags.N);
            }
        }

        // Execute relative branch conditionally
        void BranchRelative(ref uint32 cycles, IBus memory, bool condition)
        {
            Byte offset = FetchByte(ref cycles, memory);

            if (condition)
            {
                CycleTick(ref cycles); // Extra cycle when branch is taken

                Word oldPC = PC;
                PC = (Word)(PC + (sbyte)offset);

                // Extra cycle if page boundary is crossed
                if ((PC & 0xFF00) != (oldPC & 0xFF00))
                {
                    CycleTick(ref cycles);
                }
            }
        }

        // Jump Indirect with NMOS page boundary bug emulation
        void JumpIndirect(ref uint32 cycles, IBus memory)
        {
            Word pointerAddress = AddressAbsolute(ref cycles, memory);

            byte lowByte = ReadByte(ref cycles, memory, pointerAddress);

            // Replicate 6502 hardware bug: if pointer is at $xxFF, high byte is fetched from $xx00 instead of $xx+1 00
            Word highByteAddress = (Word)((pointerAddress & 0xFF00) | (Word)((pointerAddress + 1) & 0x00FF));
            byte highByte = ReadByte(ref cycles, memory, highByteAddress);

            PC = (Word)(highByte << 8 | lowByte);
        }

        void ExecuteADC(byte operand)
        {
            int carryIn = IsFlagSet(StatusFlags, ProcessorFlags.C) ? 1 : 0;
            int sum = A + operand + carryIn;
            byte binaryResult = (byte)sum;
            bool overflow = (~(A ^ operand) & (A ^ sum) & 0x80) != 0;
            bool decimalMode = IsFlagSet(StatusFlags, ProcessorFlags.D);

            if (decimalMode)
            {
                int adjusted = sum;
                if ((A & 0x0F) + (operand & 0x0F) + carryIn > 9)
                {
                    adjusted += 0x06;
                }
                bool carryOut = adjusted > 0x99;
                if (carryOut)
                {
                    adjusted += 0x60;
                }

                if (carryOut) SetFlag(ProcessorFlags.C); else ClearFlag(ProcessorFlags.C);
                A = (byte)adjusted;
            }
            else
            {
                if (sum > 0xFF) SetFlag(ProcessorFlags.C); else ClearFlag(ProcessorFlags.C);
                A = binaryResult;
            }

            if (overflow) SetFlag(ProcessorFlags.V); else ClearFlag(ProcessorFlags.V);
            SetZeroAndNegativeFlags(binaryResult);
        }

        void ExecuteSBC(byte operand)
        {
            int borrow = IsFlagSet(StatusFlags, ProcessorFlags.C) ? 0 : 1;
            int diff = A - operand - borrow;
            byte binaryResult = (byte)diff;
            bool overflow = ((A ^ operand) & (A ^ diff) & 0x80) != 0;

            if (IsFlagSet(StatusFlags, ProcessorFlags.D))
            {
                int lowNibble = (A & 0x0F) - (operand & 0x0F) - borrow;
                int highNibble = (A >> 4) - (operand >> 4);
                if (lowNibble < 0)
                {
                    lowNibble -= 6;
                    highNibble--;
                }
                if (highNibble < 0)
                {
                    highNibble -= 6;
                }
                A = (byte)((highNibble << 4) | (lowNibble & 0x0F));
            }
            else
            {
                A = (byte)diff;
            }

            if (diff >= 0) SetFlag(ProcessorFlags.C); else ClearFlag(ProcessorFlags.C);
            if (overflow) SetFlag(ProcessorFlags.V); else ClearFlag(ProcessorFlags.V);
            SetZeroAndNegativeFlags(binaryResult);
        }

        void ExecuteASL_Memory(ref uint32 cycles, IBus memory, Word address)
        {
            byte val = ReadByte(ref cycles, memory, address);
            memory.Write(address, val); // NMOS 6502 dummy write during read-modify-write
            CycleTick(ref cycles);
            if (IsBitSet(val, 7)) SetFlag(ProcessorFlags.C); else ClearFlag(ProcessorFlags.C);
            val = (byte)(val << 1);
            WriteByte(ref cycles, memory, address, val);
            SetZeroAndNegativeFlags(val);
        }

        void ExecuteLSR_Memory(ref uint32 cycles, IBus memory, Word address)
        {
            byte val = ReadByte(ref cycles, memory, address);
            memory.Write(address, val); // NMOS 6502 dummy write during read-modify-write
            CycleTick(ref cycles);
            if (IsBitSet(val, 0)) SetFlag(ProcessorFlags.C); else ClearFlag(ProcessorFlags.C);
            val = (byte)(val >> 1);
            WriteByte(ref cycles, memory, address, val);
            SetZeroAndNegativeFlags(val);
        }

        void ExecuteROL_Memory(ref uint32 cycles, IBus memory, Word address)
        {
            byte val = ReadByte(ref cycles, memory, address);
            memory.Write(address, val); // NMOS 6502 dummy write during read-modify-write
            CycleTick(ref cycles);
            byte oldC = (byte)(IsFlagSet(StatusFlags, ProcessorFlags.C) ? 1 : 0);
            if (IsBitSet(val, 7)) SetFlag(ProcessorFlags.C); else ClearFlag(ProcessorFlags.C);
            val = (byte)((val << 1) | oldC);
            WriteByte(ref cycles, memory, address, val);
            SetZeroAndNegativeFlags(val);
        }

        void ExecuteROR_Memory(ref uint32 cycles, IBus memory, Word address)
        {
            byte val = ReadByte(ref cycles, memory, address);
            memory.Write(address, val); // NMOS 6502 dummy write during read-modify-write
            CycleTick(ref cycles);
            byte oldC = (byte)(IsFlagSet(StatusFlags, ProcessorFlags.C) ? 0x80 : 0);
            if (IsBitSet(val, 0)) SetFlag(ProcessorFlags.C); else ClearFlag(ProcessorFlags.C);
            val = (byte)((val >> 1) | oldC);
            WriteByte(ref cycles, memory, address, val);
            SetZeroAndNegativeFlags(val);
        }

        void ExecuteINC(ref uint32 cycles, IBus memory, Word address)
        {
            byte val = ReadByte(ref cycles, memory, address);
            memory.Write(address, val); // NMOS 6502 dummy write during read-modify-write
            CycleTick(ref cycles);
            val++;
            WriteByte(ref cycles, memory, address, val);
            SetZeroAndNegativeFlags(val);
        }

        void ExecuteDEC(ref uint32 cycles, IBus memory, Word address)
        {
            byte val = ReadByte(ref cycles, memory, address);
            memory.Write(address, val); // NMOS 6502 dummy write during read-modify-write
            CycleTick(ref cycles);
            val--;
            WriteByte(ref cycles, memory, address, val);
            SetZeroAndNegativeFlags(val);
        }

        // Fetch the next Byte at the Program Counter
        public byte FetchByte(ref uint32 cycles, IBus memory)
        {
            byte Data = memory.Read(PC);
            PC++;

            CycleTick(ref cycles);

            return Data;
        }

        // Fetch the next two Bytes at the Program Counter
        public Word FetchWord(ref uint32 cycles, IBus memory)
        {
            byte lowByte = memory.Read(PC);
            PC++;
            CycleTick(ref cycles);

            byte highByte = memory.Read(PC);
            PC++;
            CycleTick(ref cycles);

            Word Data = (Word)(highByte << 8 | lowByte);
            return Data;
        }

        // Read a Byte from a memory adress, does not advance the Program Counter
        public byte ReadByte(ref uint32 cycles, IBus memory, Word Address)
        {
            byte Data = memory.Read(Address);

            CycleTick(ref cycles);

            return Data;
        }

        // Read the next two Bytes from a memory address, does not advance the Program Counter
        public Word ReadWord(ref uint32 cycles, IBus memory, Word address)
        {
            byte lowByte = memory.Read(address);
            CycleTick(ref cycles);

            address++;

            byte highByte = memory.Read(address);
            CycleTick(ref cycles);


            Word Data = (Word)(highByte << 8 | lowByte);
            return Data;
        }

        // Write a Byte to a memory address
        public void WriteByte(ref uint32 cycles, IBus memory, Word Address, byte Data)
        {
            memory.Write(Address, Data);

            CycleTick(ref cycles);
        }

        // Push a byte onto the Stack and decrement the Stack Pointer
        public void PushToStack(ref uint32 cycles, IBus memory, byte Data)
        {
            WriteByte(ref cycles, memory, (Word)(0x0100 + SP), Data);
            SP--;
            CycleTick(ref cycles);
        }

        // Pop a byte from the Stack and increment the Stack Pointer
        public Byte PopFromStack(ref uint32 cycles, IBus memory)
        {
            CycleTick(ref cycles);
            SP++;
            return ReadByte(ref cycles, memory, (Word)(0x0100 + SP));
        }

        // Zero Page Adressing Mode
        public byte AddressZeroPage(ref uint32 cycles, IBus memory)
        {
            byte zeroPageAddress = FetchByte(ref cycles, memory);
            return zeroPageAddress;
        }

        // X Indexed,Zero Page Addressing Mode
        public byte AddressZeroPageX(ref uint32 cycles, IBus memory)
        {
            byte zeroPageAddress = FetchByte(ref cycles, memory);
            zeroPageAddress = (byte)(zeroPageAddress + X);

            CycleTick(ref cycles);

            return zeroPageAddress;
        }

        // Y Indexed,Zero Page Addressing Mode
        public byte AddressZeroPageY(ref uint32 cycles, IBus memory)
        {
            byte zeroPageAddress = FetchByte(ref cycles, memory);
            zeroPageAddress = (byte)(zeroPageAddress + Y);

            CycleTick(ref cycles);

            return zeroPageAddress;
        }

        // Absolute Addressing Mode
        public Word AddressAbsolute(ref uint32 cycles, IBus memory)
        {
            Word address = FetchWord(ref cycles, memory);
            return address;
        }

        // X Indexed, Absolute Addressing Mode
        public Word AddressAbsoluteX(ref uint32 cycles, IBus memory, bool variableCycles = false)
        {
            Word address = FetchWord(ref cycles, memory);
            Word originalHighByte = (Word)(address & 0xFF00);
            address = (Word)(address + X);

            if (variableCycles)
            {
                // Check if the high byte has changed, indicating a page boundary crossing
                if ((address & 0xFF00) != originalHighByte)
                {
                    CycleTick(ref cycles);
                }
            }
            else
            {
                // For instructions whose clock cycles don't vary (e.g. STA)
                CycleTick(ref cycles);
            }

            return address;
        }

        // Y Indexed, Absolute Addressing Mode
        public Word AddressAbsoluteY(ref uint32 cycles, IBus memory, bool variableCycles = false)
        {
            Word address = FetchWord(ref cycles, memory);
            Word originalHighByte = (Word)(address & 0xFF00);
            address = (Word)(address + Y);

            if (variableCycles)
            {
                // Check if the high byte has changed, indicating a page boundary crossing
                if ((address & 0xFF00) != originalHighByte)
                {
                    CycleTick(ref cycles);
                }
            }
            else
            {
                CycleTick(ref cycles);
            }

            return address;
        }

        // Indirect Addressing Mode
        public Word AddressIndirect(ref uint32 cycles, IBus memory)
        {
            // The address in the instruction points to another address
            Word pointerAddress = AddressAbsolute(ref cycles, memory);

            // The absolute address we've gotten point to yet another address that holds the target data
            Word address = ReadWord(ref cycles, memory, pointerAddress);

            return address;
        }

        // Indexed Indirect, X Addressing Mode
        public Word AddressIndirectX(ref uint32 cycles, IBus memory)
        {
            // The address in the instruction points to another address
            byte zeroPageAddress = FetchByte(ref cycles, memory);
            zeroPageAddress = (byte)(zeroPageAddress + X);

            CycleTick(ref cycles);

            // The absolute address we've gotten point to yet another address that holds the target data
            Word address = ReadZeroPageWord(ref cycles, memory, zeroPageAddress);

            return address;
        }

        // Indirect Indexed,Y Addressing Mode
        public Word AddressIndirectY(ref uint32 cycles, IBus memory, bool variableCycles = false)
        {
            // The address in the instruction points to another address
            byte zeroPageAddress = FetchByte(ref cycles, memory);
            Word address = ReadZeroPageWord(ref cycles, memory, zeroPageAddress);

            Word originalHighByte = (Word)(address & 0xFF00);
            address = (Word)(address + Y);

            if (variableCycles)
            {
                // Check if the high byte has changed, indicating a page boundary crossing
                if ((address & 0xFF00) != originalHighByte)
                {
                    CycleTick(ref cycles);
                }
            }
            else
            {
                CycleTick(ref cycles);
            }

            return address;
        }

        Word ReadZeroPageWord(ref uint32 cycles, IBus memory, byte address)
        {
            byte lowByte = ReadByte(ref cycles, memory, address);
            byte highByte = ReadByte(ref cycles, memory, (byte)(address + 1));

            return (Word)(highByte << 8 | lowByte);
        }

        // Relative Addressing Mode
        public Word AddressRelative(ref uint32 cycles, IBus memory)
        {
            Byte offset = FetchByte(ref cycles, memory);

            Word address = (Word)(PC + (sbyte)offset);

            CycleTick(ref cycles);

            return address;
        }

        // Execute the instruction at the current program counter.
        public uint32 Step(IBus memory)
        {
            ulong startCycles = TotalCycles;
            Execute(HasPendingInterrupt ? 7u : 1u, memory);
            return (uint32)(TotalCycles - startCycles);
        }

        bool HasPendingInterrupt =>
            nmiPending || (irqLineAsserted && IsFlagSet(StatusFlags, ProcessorFlags.I) == false);

        bool ServicePendingInterrupt(ref uint32 cycles, IBus memory)
        {
            if (!HasPendingInterrupt)
            {
                return false;
            }

            bool serviceNmi = nmiPending;
            nmiPending = false;
            PushToStack(ref cycles, memory, (byte)(PC >> 8));
            PushToStack(ref cycles, memory, (byte)PC);
            PushToStack(ref cycles, memory, (byte)((StatusFlags & 0xEF) | 0x20));
            SetFlag(ProcessorFlags.I);
            CycleTick(ref cycles);

            Word vector = serviceNmi ? (Word)0xFFFA : (Word)0xFFFE;
            byte vectorLow = memory.Read(vector);
            byte vectorHigh = memory.Read((Word)(vector + 1));
            PC = (Word)(vectorHigh << 8 | vectorLow);
            return true;
        }

        // Execute instructions in memory for a number of clock cycles
        public void Execute(uint32 cycles, IBus memory)
        {
            while (cycles > 0)
            {
                if (ServicePendingInterrupt(ref cycles, memory))
                {
                    continue;
                }

                byte instruction = FetchByte(ref cycles, memory);

                switch (instruction)
                {
                    // Load Accumulator Register
                    case (byte)Opcodes.LDA_IM:
                        {
                            byte operand = FetchByte(ref cycles, memory);
                            A = operand;

                            SetZeroAndNegativeFlags(A);
                        }
                        break;

                    case (byte)Opcodes.LDA_ZP:
                        {
                            byte address = AddressZeroPage(ref cycles, memory);
                            byte operand = ReadByte(ref cycles, memory, address);

                            A = operand;

                            SetZeroAndNegativeFlags(A);
                        }
                        break;

                    case (byte)Opcodes.LDA_ZP_X:
                        {

                            byte address = AddressZeroPageX(ref cycles, memory);
                            byte operand = ReadByte(ref cycles, memory, address);

                            A = operand;

                            SetZeroAndNegativeFlags(A);
                        }
                        break;

                    case (byte)Opcodes.LDA_ABS:
                        {
                            Word address = AddressAbsolute(ref cycles, memory);
                            byte operand = ReadByte(ref cycles, memory, address);

                            A = operand;

                            SetZeroAndNegativeFlags(A);
                        }
                        break;

                    case (byte)Opcodes.LDA_ABS_X:
                        {
                            Word address = AddressAbsoluteX(ref cycles, memory, variableCycles: true);
                            byte operand = ReadByte(ref cycles, memory, address);

                            A = operand;

                            SetZeroAndNegativeFlags(A);
                        }
                        break;

                    case (byte)Opcodes.LDA_ABS_Y:
                        {
                            Word address = AddressAbsoluteY(ref cycles, memory, variableCycles: true);
                            byte operand = ReadByte(ref cycles, memory, address);

                            A = operand;

                            SetZeroAndNegativeFlags(A);
                        }
                        break;

                    case (byte)Opcodes.LDA_IND_X:
                        {
                            Word address = AddressIndirectX(ref cycles, memory);
                            byte operand = ReadByte(ref cycles, memory, address);

                            A = operand;

                            SetZeroAndNegativeFlags(A);
                        }
                        break;

                    case (byte)Opcodes.LDA_IND_Y:
                        {
                            Word address = AddressIndirectY(ref cycles, memory, variableCycles: true);
                            byte operand = ReadByte(ref cycles, memory, address);

                            A = operand;

                            SetZeroAndNegativeFlags(A);
                        }
                        break;

                    // Load X Register
                    case (byte)Opcodes.LDX_IM:
                        {
                            byte operand = FetchByte(ref cycles, memory);
                            X = operand;

                            SetZeroAndNegativeFlags(X);
                        }
                        break;

                    case (byte)Opcodes.LDX_ZP:
                        {
                            byte address = AddressZeroPage(ref cycles, memory);
                            byte operand = ReadByte(ref cycles, memory, address);

                            X = operand;

                            SetZeroAndNegativeFlags(X);
                        }
                        break;

                    case (byte)Opcodes.LDX_ZP_Y:
                        {

                            byte address = AddressZeroPageY(ref cycles, memory);
                            byte operand = ReadByte(ref cycles, memory, address);

                            X = operand;

                            SetZeroAndNegativeFlags(X);
                        }
                        break;

                    case (byte)Opcodes.LDX_ABS:
                        {
                            Word address = AddressAbsolute(ref cycles, memory);
                            byte operand = ReadByte(ref cycles, memory, address);

                            X = operand;

                            SetZeroAndNegativeFlags(X);
                        }
                        break;

                    case (byte)Opcodes.LDX_ABS_Y:
                        {
                            Word address = AddressAbsoluteY(ref cycles, memory, variableCycles: true);
                            byte operand = ReadByte(ref cycles, memory, address);

                            X = operand;

                            SetZeroAndNegativeFlags(X);
                        }
                        break;

                    // Load Y Register
                    case (byte)Opcodes.LDY_IM:
                        {
                            byte operand = FetchByte(ref cycles, memory);
                            Y = operand;

                            SetZeroAndNegativeFlags(Y);
                        }
                        break;

                    case (byte)Opcodes.LDY_ZP:
                        {
                            byte address = AddressZeroPage(ref cycles, memory);
                            byte operand = ReadByte(ref cycles, memory, address);

                            Y = operand;

                            SetZeroAndNegativeFlags(Y);
                        }
                        break;

                    case (byte)Opcodes.LDY_ZP_X:
                        {

                            byte address = AddressZeroPageX(ref cycles, memory);
                            byte operand = ReadByte(ref cycles, memory, address);

                            Y = operand;

                            SetZeroAndNegativeFlags(Y);
                        }
                        break;

                    case (byte)Opcodes.LDY_ABS:
                        {
                            Word address = AddressAbsolute(ref cycles, memory);
                            byte operand = ReadByte(ref cycles, memory, address);

                            Y = operand;

                            SetZeroAndNegativeFlags(Y);
                        }
                        break;

                    case (byte)Opcodes.LDY_ABS_X:
                        {
                            Word address = AddressAbsoluteX(ref cycles, memory, variableCycles: true);
                            byte operand = ReadByte(ref cycles, memory, address);

                            Y = operand;

                            SetZeroAndNegativeFlags(Y);
                        }
                        break;

                    // Store Accumulator Register
                    case (byte)Opcodes.STA_ZP:
                        {
                            byte address = AddressZeroPage(ref cycles, memory);
                            byte data = A;
                            WriteByte(ref cycles, memory, address, data);
                        }
                        break;

                    case (byte)Opcodes.STA_ZP_X:
                        {

                            byte address = AddressZeroPageX(ref cycles, memory);
                            byte data = A;
                            WriteByte(ref cycles, memory, address, data);
                        }
                        break;

                    case (byte)Opcodes.STA_ABS:
                        {
                            Word address = AddressAbsolute(ref cycles, memory);
                            byte data = A;
                            WriteByte(ref cycles, memory, address, data);
                        }
                        break;

                    case (byte)Opcodes.STA_ABS_X:
                        {
                            Word address = AddressAbsoluteX(ref cycles, memory);
                            byte data = A;
                            WriteByte(ref cycles, memory, address, data);
                        }
                        break;

                    case (byte)Opcodes.STA_ABS_Y:
                        {
                            Word address = AddressAbsoluteY(ref cycles, memory);
                            byte data = A;
                            WriteByte(ref cycles, memory, address, data);
                        }
                        break;

                    case (byte)Opcodes.STA_IND_X:
                        {
                            Word address = AddressIndirectX(ref cycles, memory);
                            byte data = A;
                            WriteByte(ref cycles, memory, address, data);
                        }
                        break;

                    case (byte)Opcodes.STA_IND_Y:
                        {
                            Word address = AddressIndirectY(ref cycles, memory);
                            byte data = A;
                            WriteByte(ref cycles, memory, address, data);
                        }
                        break;

                    // Store X Register
                    case (byte)Opcodes.STX_ZP:
                        {
                            byte address = AddressZeroPage(ref cycles, memory);
                            byte data = X;
                            WriteByte(ref cycles, memory, address, data);
                        }
                        break;

                    case (byte)Opcodes.STX_ZP_Y:
                        {

                            byte address = AddressZeroPageY(ref cycles, memory);
                            byte data = X;
                            WriteByte(ref cycles, memory, address, data);
                        }
                        break;

                    case (byte)Opcodes.STX_ABS:
                        {
                            Word address = AddressAbsolute(ref cycles, memory);
                            byte data = X;
                            WriteByte(ref cycles, memory, address, data);
                        }
                        break;

                    // Store Y Register
                    case (byte)Opcodes.STY_ZP:
                        {
                            byte address = AddressZeroPage(ref cycles, memory);
                            byte data = Y;
                            WriteByte(ref cycles, memory, address, data);
                        }
                        break;

                    case (byte)Opcodes.STY_ZP_X:
                        {

                            byte address = AddressZeroPageX(ref cycles, memory);
                            byte data = Y;
                            WriteByte(ref cycles, memory, address, data);
                        }
                        break;

                    case (byte)Opcodes.STY_ABS:
                        {
                            Word address = AddressAbsolute(ref cycles, memory);
                            byte data = Y;
                            WriteByte(ref cycles, memory, address, data);
                        }
                        break;

                    // Transfer Accumulator to X Register
                    case (byte)Opcodes.TAX:
                        {
                            X = A;
                            CycleTick(ref cycles);
                            SetZeroAndNegativeFlags(X);
                        }
                        break;

                    // Transfer Accumulator to Y Register
                    case (byte)Opcodes.TAY:
                        {
                            Y = A;
                            CycleTick(ref cycles);
                            SetZeroAndNegativeFlags(Y);
                        }
                        break;

                    // Transfer X to Accumulator Register
                    case (byte)Opcodes.TXA:
                        {
                            A = X;
                            CycleTick(ref cycles);
                            SetZeroAndNegativeFlags(A);
                        }
                        break;

                    // Transfer Y to Accumulator Register
                    case (byte)Opcodes.TYA:
                        {
                            A = Y;
                            CycleTick(ref cycles);
                            SetZeroAndNegativeFlags(A);
                        }
                        break;

                    // Transfer Stack Pointer to X Register
                    case (byte)Opcodes.TSX:
                        {
                            X = SP;
                            CycleTick(ref cycles);
                            SetZeroAndNegativeFlags(X);
                        }
                        break;

                    // Transfer X to Stack Pointer Register
                    case (byte)Opcodes.TXS:
                        {
                            SP = X;
                            CycleTick(ref cycles);
                        }
                        break;

                    // Push Accumulator
                    case (byte)Opcodes.PHA:
                        {
                            Byte data = A;
                            PushToStack(ref cycles, memory, data);
                        }
                        break;

                    // Push Processor Status
                    case (byte)Opcodes.PHP:
                        {
                            Byte data = (byte)(StatusFlags | 0x30);
                            PushToStack(ref cycles, memory, data);
                        }
                        break;

                    // Pull Accumulator
                    case (byte)Opcodes.PLA:
                        {
                            Byte data = PopFromStack(ref cycles, memory);
                            A = data;
                            CycleTick(ref cycles);
                            SetZeroAndNegativeFlags(A);
                        }
                        break;

                    // Pull Processor Status
                    case (byte)Opcodes.PLP:
                        {
                            Byte data = PopFromStack(ref cycles, memory);
                            StatusFlags = (byte)((data & 0xEF) | 0x20);
                            CycleTick(ref cycles);
                        }
                        break;

                    // Flag Operations
                    case (byte)Opcodes.CLC:
                        ClearFlag(ProcessorFlags.C);
                        CycleTick(ref cycles);
                        break;

                    case (byte)Opcodes.SEC:
                        SetFlag(ProcessorFlags.C);
                        CycleTick(ref cycles);
                        break;

                    case (byte)Opcodes.CLI:
                        ClearFlag(ProcessorFlags.I);
                        CycleTick(ref cycles);
                        break;

                    case (byte)Opcodes.SEI:
                        SetFlag(ProcessorFlags.I);
                        CycleTick(ref cycles);
                        break;

                    case (byte)Opcodes.CLV:
                        ClearFlag(ProcessorFlags.V);
                        CycleTick(ref cycles);
                        break;

                    case (byte)Opcodes.CLD:
                        ClearFlag(ProcessorFlags.D);
                        CycleTick(ref cycles);
                        break;

                    case (byte)Opcodes.SED:
                        SetFlag(ProcessorFlags.D);
                        CycleTick(ref cycles);
                        break;

                    // No Operation
                    case (byte)Opcodes.NOP:
                        CycleTick(ref cycles);
                        break;

                    // Register Increments and Decrements
                    case (byte)Opcodes.INX:
                        X = (byte)(X + 1);
                        CycleTick(ref cycles);
                        SetZeroAndNegativeFlags(X);
                        break;

                    case (byte)Opcodes.DEX:
                        X = (byte)(X - 1);
                        CycleTick(ref cycles);
                        SetZeroAndNegativeFlags(X);
                        break;

                    case (byte)Opcodes.INY:
                        Y = (byte)(Y + 1);
                        CycleTick(ref cycles);
                        SetZeroAndNegativeFlags(Y);
                        break;

                    case (byte)Opcodes.DEY:
                        Y = (byte)(Y - 1);
                        CycleTick(ref cycles);
                        SetZeroAndNegativeFlags(Y);
                        break;

                    // Logical AND
                    case (byte)Opcodes.AND_IM:
                        {
                            byte operand = FetchByte(ref cycles, memory);
                            A &= operand;
                            SetZeroAndNegativeFlags(A);
                        }
                        break;

                    case (byte)Opcodes.AND_ZP:
                        {
                            byte address = AddressZeroPage(ref cycles, memory);
                            byte operand = ReadByte(ref cycles, memory, address);
                            A &= operand;
                            SetZeroAndNegativeFlags(A);
                        }
                        break;

                    case (byte)Opcodes.AND_ZP_X:
                        {
                            byte address = AddressZeroPageX(ref cycles, memory);
                            byte operand = ReadByte(ref cycles, memory, address);
                            A &= operand;
                            SetZeroAndNegativeFlags(A);
                        }
                        break;

                    case (byte)Opcodes.AND_ABS:
                        {
                            Word address = AddressAbsolute(ref cycles, memory);
                            byte operand = ReadByte(ref cycles, memory, address);
                            A &= operand;
                            SetZeroAndNegativeFlags(A);
                        }
                        break;

                    case (byte)Opcodes.AND_ABS_X:
                        {
                            Word address = AddressAbsoluteX(ref cycles, memory, variableCycles: true);
                            byte operand = ReadByte(ref cycles, memory, address);
                            A &= operand;
                            SetZeroAndNegativeFlags(A);
                        }
                        break;

                    case (byte)Opcodes.AND_ABS_Y:
                        {
                            Word address = AddressAbsoluteY(ref cycles, memory, variableCycles: true);
                            byte operand = ReadByte(ref cycles, memory, address);
                            A &= operand;
                            SetZeroAndNegativeFlags(A);
                        }
                        break;

                    case (byte)Opcodes.AND_IND_X:
                        {
                            Word address = AddressIndirectX(ref cycles, memory);
                            byte operand = ReadByte(ref cycles, memory, address);
                            A &= operand;
                            SetZeroAndNegativeFlags(A);
                        }
                        break;

                    case (byte)Opcodes.AND_IND_Y:
                        {
                            Word address = AddressIndirectY(ref cycles, memory, variableCycles: true);
                            byte operand = ReadByte(ref cycles, memory, address);
                            A &= operand;
                            SetZeroAndNegativeFlags(A);
                        }
                        break;

                    // Logical Inclusive OR
                    case (byte)Opcodes.ORA_IM:
                        {
                            byte operand = FetchByte(ref cycles, memory);
                            A |= operand;
                            SetZeroAndNegativeFlags(A);
                        }
                        break;

                    case (byte)Opcodes.ORA_ZP:
                        {
                            byte address = AddressZeroPage(ref cycles, memory);
                            byte operand = ReadByte(ref cycles, memory, address);
                            A |= operand;
                            SetZeroAndNegativeFlags(A);
                        }
                        break;

                    case (byte)Opcodes.ORA_ZP_X:
                        {
                            byte address = AddressZeroPageX(ref cycles, memory);
                            byte operand = ReadByte(ref cycles, memory, address);
                            A |= operand;
                            SetZeroAndNegativeFlags(A);
                        }
                        break;

                    case (byte)Opcodes.ORA_ABS:
                        {
                            Word address = AddressAbsolute(ref cycles, memory);
                            byte operand = ReadByte(ref cycles, memory, address);
                            A |= operand;
                            SetZeroAndNegativeFlags(A);
                        }
                        break;

                    case (byte)Opcodes.ORA_ABS_X:
                        {
                            Word address = AddressAbsoluteX(ref cycles, memory, variableCycles: true);
                            byte operand = ReadByte(ref cycles, memory, address);
                            A |= operand;
                            SetZeroAndNegativeFlags(A);
                        }
                        break;

                    case (byte)Opcodes.ORA_ABS_Y:
                        {
                            Word address = AddressAbsoluteY(ref cycles, memory, variableCycles: true);
                            byte operand = ReadByte(ref cycles, memory, address);
                            A |= operand;
                            SetZeroAndNegativeFlags(A);
                        }
                        break;

                    case (byte)Opcodes.ORA_IND_X:
                        {
                            Word address = AddressIndirectX(ref cycles, memory);
                            byte operand = ReadByte(ref cycles, memory, address);
                            A |= operand;
                            SetZeroAndNegativeFlags(A);
                        }
                        break;

                    case (byte)Opcodes.ORA_IND_Y:
                        {
                            Word address = AddressIndirectY(ref cycles, memory, variableCycles: true);
                            byte operand = ReadByte(ref cycles, memory, address);
                            A |= operand;
                            SetZeroAndNegativeFlags(A);
                        }
                        break;

                    // Logical Exclusive OR
                    case (byte)Opcodes.EOR_IM:
                        {
                            byte operand = FetchByte(ref cycles, memory);
                            A ^= operand;
                            SetZeroAndNegativeFlags(A);
                        }
                        break;

                    case (byte)Opcodes.EOR_ZP:
                        {
                            byte address = AddressZeroPage(ref cycles, memory);
                            byte operand = ReadByte(ref cycles, memory, address);
                            A ^= operand;
                            SetZeroAndNegativeFlags(A);
                        }
                        break;

                    case (byte)Opcodes.EOR_ZP_X:
                        {
                            byte address = AddressZeroPageX(ref cycles, memory);
                            byte operand = ReadByte(ref cycles, memory, address);
                            A ^= operand;
                            SetZeroAndNegativeFlags(A);
                        }
                        break;

                    case (byte)Opcodes.EOR_ABS:
                        {
                            Word address = AddressAbsolute(ref cycles, memory);
                            byte operand = ReadByte(ref cycles, memory, address);
                            A ^= operand;
                            SetZeroAndNegativeFlags(A);
                        }
                        break;

                    case (byte)Opcodes.EOR_ABS_X:
                        {
                            Word address = AddressAbsoluteX(ref cycles, memory, variableCycles: true);
                            byte operand = ReadByte(ref cycles, memory, address);
                            A ^= operand;
                            SetZeroAndNegativeFlags(A);
                        }
                        break;

                    case (byte)Opcodes.EOR_ABS_Y:
                        {
                            Word address = AddressAbsoluteY(ref cycles, memory, variableCycles: true);
                            byte operand = ReadByte(ref cycles, memory, address);
                            A ^= operand;
                            SetZeroAndNegativeFlags(A);
                        }
                        break;

                    case (byte)Opcodes.EOR_IND_X:
                        {
                            Word address = AddressIndirectX(ref cycles, memory);
                            byte operand = ReadByte(ref cycles, memory, address);
                            A ^= operand;
                            SetZeroAndNegativeFlags(A);
                        }
                        break;

                    case (byte)Opcodes.EOR_IND_Y:
                        {
                            Word address = AddressIndirectY(ref cycles, memory, variableCycles: true);
                            byte operand = ReadByte(ref cycles, memory, address);
                            A ^= operand;
                            SetZeroAndNegativeFlags(A);
                        }
                        break;

                    // Bit Test
                    case (byte)Opcodes.BIT_ZP:
                        {
                            byte address = AddressZeroPage(ref cycles, memory);
                            byte operand = ReadByte(ref cycles, memory, address);
                            if ((A & operand) == 0) SetFlag(ProcessorFlags.Z); else ClearFlag(ProcessorFlags.Z);
                            if (IsBitSet(operand, 6)) SetFlag(ProcessorFlags.V); else ClearFlag(ProcessorFlags.V);
                            if (IsBitSet(operand, 7)) SetFlag(ProcessorFlags.N); else ClearFlag(ProcessorFlags.N);
                        }
                        break;

                    case (byte)Opcodes.BIT_ABS:
                        {
                            Word address = AddressAbsolute(ref cycles, memory);
                            byte operand = ReadByte(ref cycles, memory, address);
                            if ((A & operand) == 0) SetFlag(ProcessorFlags.Z); else ClearFlag(ProcessorFlags.Z);
                            if (IsBitSet(operand, 6)) SetFlag(ProcessorFlags.V); else ClearFlag(ProcessorFlags.V);
                            if (IsBitSet(operand, 7)) SetFlag(ProcessorFlags.N); else ClearFlag(ProcessorFlags.N);
                        }
                        break;

                    // Compare Accumulator
                    case (byte)Opcodes.CMP_IM:
                        {
                            byte operand = FetchByte(ref cycles, memory);
                            SetCompareFlags(A, operand);
                        }
                        break;

                    case (byte)Opcodes.CMP_ZP:
                        {
                            byte address = AddressZeroPage(ref cycles, memory);
                            byte operand = ReadByte(ref cycles, memory, address);
                            SetCompareFlags(A, operand);
                        }
                        break;

                    case (byte)Opcodes.CMP_ZP_X:
                        {
                            byte address = AddressZeroPageX(ref cycles, memory);
                            byte operand = ReadByte(ref cycles, memory, address);
                            SetCompareFlags(A, operand);
                        }
                        break;

                    case (byte)Opcodes.CMP_ABS:
                        {
                            Word address = AddressAbsolute(ref cycles, memory);
                            byte operand = ReadByte(ref cycles, memory, address);
                            SetCompareFlags(A, operand);
                        }
                        break;

                    case (byte)Opcodes.CMP_ABS_X:
                        {
                            Word address = AddressAbsoluteX(ref cycles, memory, variableCycles: true);
                            byte operand = ReadByte(ref cycles, memory, address);
                            SetCompareFlags(A, operand);
                        }
                        break;

                    case (byte)Opcodes.CMP_ABS_Y:
                        {
                            Word address = AddressAbsoluteY(ref cycles, memory, variableCycles: true);
                            byte operand = ReadByte(ref cycles, memory, address);
                            SetCompareFlags(A, operand);
                        }
                        break;

                    case (byte)Opcodes.CMP_IND_X:
                        {
                            Word address = AddressIndirectX(ref cycles, memory);
                            byte operand = ReadByte(ref cycles, memory, address);
                            SetCompareFlags(A, operand);
                        }
                        break;

                    case (byte)Opcodes.CMP_IND_Y:
                        {
                            Word address = AddressIndirectY(ref cycles, memory, variableCycles: true);
                            byte operand = ReadByte(ref cycles, memory, address);
                            SetCompareFlags(A, operand);
                        }
                        break;

                    // Compare X Register
                    case (byte)Opcodes.CPX_IM:
                        {
                            byte operand = FetchByte(ref cycles, memory);
                            SetCompareFlags(X, operand);
                        }
                        break;

                    case (byte)Opcodes.CPX_ZP:
                        {
                            byte address = AddressZeroPage(ref cycles, memory);
                            byte operand = ReadByte(ref cycles, memory, address);
                            SetCompareFlags(X, operand);
                        }
                        break;

                    case (byte)Opcodes.CPX_ABS:
                        {
                            Word address = AddressAbsolute(ref cycles, memory);
                            byte operand = ReadByte(ref cycles, memory, address);
                            SetCompareFlags(X, operand);
                        }
                        break;

                    // Compare Y Register
                    case (byte)Opcodes.CPY_IM:
                        {
                            byte operand = FetchByte(ref cycles, memory);
                            SetCompareFlags(Y, operand);
                        }
                        break;

                    case (byte)Opcodes.CPY_ZP:
                        {
                            byte address = AddressZeroPage(ref cycles, memory);
                            byte operand = ReadByte(ref cycles, memory, address);
                            SetCompareFlags(Y, operand);
                        }
                        break;

                    case (byte)Opcodes.CPY_ABS:
                        {
                            Word address = AddressAbsolute(ref cycles, memory);
                            byte operand = ReadByte(ref cycles, memory, address);
                            SetCompareFlags(Y, operand);
                        }
                        break;

                    // Branch Instructions
                    case (byte)Opcodes.BCC:
                        BranchRelative(ref cycles, memory, !IsFlagSet(StatusFlags, ProcessorFlags.C));
                        break;

                    case (byte)Opcodes.BCS:
                        BranchRelative(ref cycles, memory, IsFlagSet(StatusFlags, ProcessorFlags.C));
                        break;

                    case (byte)Opcodes.BEQ:
                        BranchRelative(ref cycles, memory, IsFlagSet(StatusFlags, ProcessorFlags.Z));
                        break;

                    case (byte)Opcodes.BNE:
                        BranchRelative(ref cycles, memory, !IsFlagSet(StatusFlags, ProcessorFlags.Z));
                        break;

                    case (byte)Opcodes.BMI:
                        BranchRelative(ref cycles, memory, IsFlagSet(StatusFlags, ProcessorFlags.N));
                        break;

                    case (byte)Opcodes.BPL:
                        BranchRelative(ref cycles, memory, !IsFlagSet(StatusFlags, ProcessorFlags.N));
                        break;

                    case (byte)Opcodes.BVC:
                        BranchRelative(ref cycles, memory, !IsFlagSet(StatusFlags, ProcessorFlags.V));
                        break;

                    case (byte)Opcodes.BVS:
                        BranchRelative(ref cycles, memory, IsFlagSet(StatusFlags, ProcessorFlags.V));
                        break;

                    // Jump Instructions
                    case (byte)Opcodes.JMP_ABS:
                        {
                            Word address = AddressAbsolute(ref cycles, memory);
                            PC = address;
                        }
                        break;

                    case (byte)Opcodes.JMP_IND:
                        {
                            JumpIndirect(ref cycles, memory);
                        }
                        break;

                    // Subroutines
                    case (byte)Opcodes.JSR:
                        {
                            byte lowByte = FetchByte(ref cycles, memory);
                            Word returnAddress = PC;
                            CycleTick(ref cycles);
                            WriteByte(ref cycles, memory, (Word)(0x0100 + SP), (byte)(returnAddress >> 8));
                            SP--;
                            WriteByte(ref cycles, memory, (Word)(0x0100 + SP), (byte)returnAddress);
                            SP--;
                            byte highByte = FetchByte(ref cycles, memory);
                            PC = (Word)(highByte << 8 | lowByte);
                        }
                        break;

                    case (byte)Opcodes.RTS:
                        {
                            CycleTick(ref cycles);
                            SP++;
                            byte lowByte = ReadByte(ref cycles, memory, (Word)(0x0100 + SP));
                            SP++;
                            byte highByte = ReadByte(ref cycles, memory, (Word)(0x0100 + SP));
                            CycleTick(ref cycles);
                            CycleTick(ref cycles);
                            PC = (Word)(((highByte << 8) | lowByte) + 1);
                        }
                        break;

                    // System Interrupts
                    case (byte)Opcodes.BRK:
                        {
                            PC++; // Skip padding byte
                            PushToStack(ref cycles, memory, (byte)(PC >> 8));
                            PushToStack(ref cycles, memory, (byte)(PC & 0xFF));
                            PushToStack(ref cycles, memory, (byte)(StatusFlags | 0x30)); // Break flag (bit 4) and bit 5 set
                            SetFlag(ProcessorFlags.I);
                            byte vectorLow = memory.Read(0xFFFE);
                            byte vectorHigh = memory.Read(0xFFFF);
                            PC = (Word)(vectorHigh << 8 | vectorLow);
                        }
                        break;

                    case (byte)Opcodes.RTI:
                        {
                            CycleTick(ref cycles);
                            SP++;
                            byte p = ReadByte(ref cycles, memory, (Word)(0x0100 + SP));
                            StatusFlags = (byte)((p & 0xEF) | 0x20); // Clear B flag, set bit 5
                            SP++;
                            byte lowByte = ReadByte(ref cycles, memory, (Word)(0x0100 + SP));
                            SP++;
                            byte highByte = ReadByte(ref cycles, memory, (Word)(0x0100 + SP));
                            CycleTick(ref cycles);
                            PC = (Word)(highByte << 8 | lowByte);
                        }
                        break;

                    // ADC (Add with Carry)
                    case (byte)Opcodes.ADC_IM:
                        {
                            byte operand = FetchByte(ref cycles, memory);
                            ExecuteADC(operand);
                        }
                        break;

                    case (byte)Opcodes.ADC_ZP:
                        {
                            byte address = AddressZeroPage(ref cycles, memory);
                            byte operand = ReadByte(ref cycles, memory, address);
                            ExecuteADC(operand);
                        }
                        break;

                    case (byte)Opcodes.ADC_ZP_X:
                        {
                            byte address = AddressZeroPageX(ref cycles, memory);
                            byte operand = ReadByte(ref cycles, memory, address);
                            ExecuteADC(operand);
                        }
                        break;

                    case (byte)Opcodes.ADC_ABS:
                        {
                            Word address = AddressAbsolute(ref cycles, memory);
                            byte operand = ReadByte(ref cycles, memory, address);
                            ExecuteADC(operand);
                        }
                        break;

                    case (byte)Opcodes.ADC_ABS_X:
                        {
                            Word address = AddressAbsoluteX(ref cycles, memory, variableCycles: true);
                            byte operand = ReadByte(ref cycles, memory, address);
                            ExecuteADC(operand);
                        }
                        break;

                    case (byte)Opcodes.ADC_ABS_Y:
                        {
                            Word address = AddressAbsoluteY(ref cycles, memory, variableCycles: true);
                            byte operand = ReadByte(ref cycles, memory, address);
                            ExecuteADC(operand);
                        }
                        break;

                    case (byte)Opcodes.ADC_IND_X:
                        {
                            Word address = AddressIndirectX(ref cycles, memory);
                            byte operand = ReadByte(ref cycles, memory, address);
                            ExecuteADC(operand);
                        }
                        break;

                    case (byte)Opcodes.ADC_IND_Y:
                        {
                            Word address = AddressIndirectY(ref cycles, memory, variableCycles: true);
                            byte operand = ReadByte(ref cycles, memory, address);
                            ExecuteADC(operand);
                        }
                        break;

                    // SBC (Subtract with Carry)
                    case (byte)Opcodes.SBC_IM:
                        {
                            byte operand = FetchByte(ref cycles, memory);
                            ExecuteSBC(operand);
                        }
                        break;

                    case (byte)Opcodes.SBC_ZP:
                        {
                            byte address = AddressZeroPage(ref cycles, memory);
                            byte operand = ReadByte(ref cycles, memory, address);
                            ExecuteSBC(operand);
                        }
                        break;

                    case (byte)Opcodes.SBC_ZP_X:
                        {
                            byte address = AddressZeroPageX(ref cycles, memory);
                            byte operand = ReadByte(ref cycles, memory, address);
                            ExecuteSBC(operand);
                        }
                        break;

                    case (byte)Opcodes.SBC_ABS:
                        {
                            Word address = AddressAbsolute(ref cycles, memory);
                            byte operand = ReadByte(ref cycles, memory, address);
                            ExecuteSBC(operand);
                        }
                        break;

                    case (byte)Opcodes.SBC_ABS_X:
                        {
                            Word address = AddressAbsoluteX(ref cycles, memory, variableCycles: true);
                            byte operand = ReadByte(ref cycles, memory, address);
                            ExecuteSBC(operand);
                        }
                        break;

                    case (byte)Opcodes.SBC_ABS_Y:
                        {
                            Word address = AddressAbsoluteY(ref cycles, memory, variableCycles: true);
                            byte operand = ReadByte(ref cycles, memory, address);
                            ExecuteSBC(operand);
                        }
                        break;

                    case (byte)Opcodes.SBC_IND_X:
                        {
                            Word address = AddressIndirectX(ref cycles, memory);
                            byte operand = ReadByte(ref cycles, memory, address);
                            ExecuteSBC(operand);
                        }
                        break;

                    case (byte)Opcodes.SBC_IND_Y:
                        {
                            Word address = AddressIndirectY(ref cycles, memory, variableCycles: true);
                            byte operand = ReadByte(ref cycles, memory, address);
                            ExecuteSBC(operand);
                        }
                        break;

                    // INC (Increment Memory)
                    case (byte)Opcodes.INC_ZP:
                        {
                            byte address = AddressZeroPage(ref cycles, memory);
                            ExecuteINC(ref cycles, memory, address);
                        }
                        break;

                    case (byte)Opcodes.INC_ZP_X:
                        {
                            byte address = AddressZeroPageX(ref cycles, memory);
                            ExecuteINC(ref cycles, memory, address);
                        }
                        break;

                    case (byte)Opcodes.INC_ABS:
                        {
                            Word address = AddressAbsolute(ref cycles, memory);
                            ExecuteINC(ref cycles, memory, address);
                        }
                        break;

                    case (byte)Opcodes.INC_ABS_X:
                        {
                            Word address = AddressAbsoluteX(ref cycles, memory);
                            ExecuteINC(ref cycles, memory, address);
                        }
                        break;

                    // DEC (Decrement Memory)
                    case (byte)Opcodes.DEC_ZP:
                        {
                            byte address = AddressZeroPage(ref cycles, memory);
                            ExecuteDEC(ref cycles, memory, address);
                        }
                        break;

                    case (byte)Opcodes.DEC_ZP_X:
                        {
                            byte address = AddressZeroPageX(ref cycles, memory);
                            ExecuteDEC(ref cycles, memory, address);
                        }
                        break;

                    case (byte)Opcodes.DEC_ABS:
                        {
                            Word address = AddressAbsolute(ref cycles, memory);
                            ExecuteDEC(ref cycles, memory, address);
                        }
                        break;

                    case (byte)Opcodes.DEC_ABS_X:
                        {
                            Word address = AddressAbsoluteX(ref cycles, memory);
                            ExecuteDEC(ref cycles, memory, address);
                        }
                        break;

                    // ASL (Arithmetic Shift Left)
                    case (byte)Opcodes.ASL_ACC:
                        {
                            if (IsBitSet(A, 7)) SetFlag(ProcessorFlags.C); else ClearFlag(ProcessorFlags.C);
                            A = (byte)(A << 1);
                            CycleTick(ref cycles);
                            SetZeroAndNegativeFlags(A);
                        }
                        break;

                    case (byte)Opcodes.ASL_ZP:
                        {
                            byte address = AddressZeroPage(ref cycles, memory);
                            ExecuteASL_Memory(ref cycles, memory, address);
                        }
                        break;

                    case (byte)Opcodes.ASL_ZP_X:
                        {
                            byte address = AddressZeroPageX(ref cycles, memory);
                            ExecuteASL_Memory(ref cycles, memory, address);
                        }
                        break;

                    case (byte)Opcodes.ASL_ABS:
                        {
                            Word address = AddressAbsolute(ref cycles, memory);
                            ExecuteASL_Memory(ref cycles, memory, address);
                        }
                        break;

                    case (byte)Opcodes.ASL_ABS_X:
                        {
                            Word address = AddressAbsoluteX(ref cycles, memory);
                            ExecuteASL_Memory(ref cycles, memory, address);
                        }
                        break;

                    // LSR (Logical Shift Right)
                    case (byte)Opcodes.LSR_ACC:
                        {
                            if (IsBitSet(A, 0)) SetFlag(ProcessorFlags.C); else ClearFlag(ProcessorFlags.C);
                            A = (byte)(A >> 1);
                            CycleTick(ref cycles);
                            SetZeroAndNegativeFlags(A);
                        }
                        break;

                    case (byte)Opcodes.LSR_ZP:
                        {
                            byte address = AddressZeroPage(ref cycles, memory);
                            ExecuteLSR_Memory(ref cycles, memory, address);
                        }
                        break;

                    case (byte)Opcodes.LSR_ZP_X:
                        {
                            byte address = AddressZeroPageX(ref cycles, memory);
                            ExecuteLSR_Memory(ref cycles, memory, address);
                        }
                        break;

                    case (byte)Opcodes.LSR_ABS:
                        {
                            Word address = AddressAbsolute(ref cycles, memory);
                            ExecuteLSR_Memory(ref cycles, memory, address);
                        }
                        break;

                    case (byte)Opcodes.LSR_ABS_X:
                        {
                            Word address = AddressAbsoluteX(ref cycles, memory);
                            ExecuteLSR_Memory(ref cycles, memory, address);
                        }
                        break;

                    // ROL (Rotate Left)
                    case (byte)Opcodes.ROL_ACC:
                        {
                            byte oldC = (byte)(IsFlagSet(StatusFlags, ProcessorFlags.C) ? 1 : 0);
                            if (IsBitSet(A, 7)) SetFlag(ProcessorFlags.C); else ClearFlag(ProcessorFlags.C);
                            A = (byte)((A << 1) | oldC);
                            CycleTick(ref cycles);
                            SetZeroAndNegativeFlags(A);
                        }
                        break;

                    case (byte)Opcodes.ROL_ZP:
                        {
                            byte address = AddressZeroPage(ref cycles, memory);
                            ExecuteROL_Memory(ref cycles, memory, address);
                        }
                        break;

                    case (byte)Opcodes.ROL_ZP_X:
                        {
                            byte address = AddressZeroPageX(ref cycles, memory);
                            ExecuteROL_Memory(ref cycles, memory, address);
                        }
                        break;

                    case (byte)Opcodes.ROL_ABS:
                        {
                            Word address = AddressAbsolute(ref cycles, memory);
                            ExecuteROL_Memory(ref cycles, memory, address);
                        }
                        break;

                    case (byte)Opcodes.ROL_ABS_X:
                        {
                            Word address = AddressAbsoluteX(ref cycles, memory);
                            ExecuteROL_Memory(ref cycles, memory, address);
                        }
                        break;

                    // ROR (Rotate Right)
                    case (byte)Opcodes.ROR_ACC:
                        {
                            byte oldC = (byte)(IsFlagSet(StatusFlags, ProcessorFlags.C) ? 0x80 : 0);
                            if (IsBitSet(A, 0)) SetFlag(ProcessorFlags.C); else ClearFlag(ProcessorFlags.C);
                            A = (byte)((A >> 1) | oldC);
                            CycleTick(ref cycles);
                            SetZeroAndNegativeFlags(A);
                        }
                        break;

                    case (byte)Opcodes.ROR_ZP:
                        {
                            byte address = AddressZeroPage(ref cycles, memory);
                            ExecuteROR_Memory(ref cycles, memory, address);
                        }
                        break;

                    case (byte)Opcodes.ROR_ZP_X:
                        {
                            byte address = AddressZeroPageX(ref cycles, memory);
                            ExecuteROR_Memory(ref cycles, memory, address);
                        }
                        break;

                    case (byte)Opcodes.ROR_ABS:
                        {
                            Word address = AddressAbsolute(ref cycles, memory);
                            ExecuteROR_Memory(ref cycles, memory, address);
                        }
                        break;

                    case (byte)Opcodes.ROR_ABS_X:
                        {
                            Word address = AddressAbsoluteX(ref cycles, memory);
                            ExecuteROR_Memory(ref cycles, memory, address);
                        }
                        break;

                    default:
                        {
                            throw new InvalidOperationException($"Unsupported opcode '0x{instruction:X2}' at address '0x{(PC - 1):X4}'");
                        }
                }

            }
        }
    }

    // Emulate 6502 memory
    public class Memory : IBus
    {
        public const uint32 MAX_MEMORY = 1024 * 64;
        public readonly Byte[] Data;

        public Memory()
        {
            Data = new Byte[MAX_MEMORY];
        }

        // Allow reading from and writing to memory
        public byte this[uint32 address]
        {
            get
            {
                if (address >= MAX_MEMORY)
                    throw new IndexOutOfRangeException("Index out of range.");
                return Data[address];
            }
            set
            {
                if (address >= MAX_MEMORY)
                    throw new IndexOutOfRangeException("Index out of range.");
                Data[address] = value;
            }
        }

        public byte Read(Word address) => this[address];

        public void Write(Word address, byte data) => this[address] = data;

        // Initialize Memory with 0s
        public void Initialize()
        {
            Array.Clear(Data, 0, Data.Length);
        }
    }
}
