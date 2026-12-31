using System;

namespace LA6502.Types
{
    public enum ProcessorFlags
    {
        C = 0,      // Carry Flag
        Z = 1,      // Zero Flag
        I = 2,      // Interupt Disable Flag
        D = 3,      // Decimal Flag
        B = 4,      // Break Flag
        V = 6,      // Overflow Flag
        N = 7,      // Negative Flag
    }

    public enum Opcodes : byte
    {
        // Load Accumulator Register
        LDA_IM = 0xA9,
        LDA_ZP = 0xA5,
        LDA_ZP_X = 0xB5,
        LDA_ABS = 0xAD,
        LDA_ABS_X = 0xBD,
        LDA_ABS_Y = 0xB9,
        LDA_IND_X = 0xA1,
        LDA_IND_Y = 0xB1,

        // Load X Register
        LDX_IM = 0xA2,
        LDX_ZP = 0xA6,
        LDX_ZP_Y = 0xB6,
        LDX_ABS = 0xAE,
        LDX_ABS_Y = 0xBE,

        // Load Y Register
        LDY_IM = 0xA0,
        LDY_ZP = 0xA4,
        LDY_ZP_X = 0xB4,
        LDY_ABS = 0xAC,
        LDY_ABS_X = 0xBC,

        // Store Accumulator Register
        STA_ZP = 0x85,
        STA_ZP_X = 0x95,
        STA_ABS = 0x8D,
        STA_ABS_X = 0x9D,
        STA_ABS_Y = 0x99,
        STA_IND_X = 0x81,
        STA_IND_Y = 0x91,

        // Store X Register
        STX_ZP = 0x86,
        STX_ZP_Y = 0x96,
        STX_ABS = 0x8E,

        // Store Y Register
        STY_ZP = 0x84,
        STY_ZP_X = 0x94,
        STY_ABS = 0x8C,

        // Register Transfers
        TAX = 0xAA,
        TXA = 0x8A,
        TAY = 0xA8,
        TYA = 0x98,

        // Stack Operations
        TSX = 0xBA,
        TXS = 0x9A,
        PHA = 0x48,
        PHP = 0x08,
        PLA = 0x68,
        PLP = 0x28,

        // Flag Operations
        CLC = 0x18,
        SEC = 0x38,
        CLI = 0x58,
        SEI = 0x78,
        CLV = 0xB8,
        CLD = 0xD8,
        SED = 0xF8,

        // No Operation
        NOP = 0xEA,

        // Register Increments and Decrements
        INX = 0xE8,
        DEX = 0xCA,
        INY = 0xC8,
        DEY = 0x88,

        // Logical AND
        AND_IM = 0x29,
        AND_ZP = 0x25,
        AND_ZP_X = 0x35,
        AND_ABS = 0x2D,
        AND_ABS_X = 0x3D,
        AND_ABS_Y = 0x39,
        AND_IND_X = 0x21,
        AND_IND_Y = 0x31,

        // Logical Inclusive OR
        ORA_IM = 0x09,
        ORA_ZP = 0x05,
        ORA_ZP_X = 0x15,
        ORA_ABS = 0x0D,
        ORA_ABS_X = 0x1D,
        ORA_ABS_Y = 0x19,
        ORA_IND_X = 0x01,
        ORA_IND_Y = 0x11,

        // Logical Exclusive OR
        EOR_IM = 0x49,
        EOR_ZP = 0x45,
        EOR_ZP_X = 0x55,
        EOR_ABS = 0x4D,
        EOR_ABS_X = 0x5D,
        EOR_ABS_Y = 0x59,
        EOR_IND_X = 0x41,
        EOR_IND_Y = 0x51,

        // Bit Test
        BIT_ZP = 0x24,
        BIT_ABS = 0x2C,

        // Compare Accumulator
        CMP_IM = 0xC9,
        CMP_ZP = 0xC5,
        CMP_ZP_X = 0xD5,
        CMP_ABS = 0xCD,
        CMP_ABS_X = 0xDD,
        CMP_ABS_Y = 0xD9,
        CMP_IND_X = 0xC1,
        CMP_IND_Y = 0xD1,

        // Compare X Register
        CPX_IM = 0xE0,
        CPX_ZP = 0xE4,
        CPX_ABS = 0xEC,

        // Compare Y Register
        CPY_IM = 0xC0,
        CPY_ZP = 0xC4,
        CPY_ABS = 0xCC,

        // Branch Instructions
        BCC = 0x90,
        BCS = 0xB0,
        BEQ = 0xF0,
        BNE = 0xD0,
        BMI = 0x30,
        BPL = 0x10,
        BVC = 0x50,
        BVS = 0x70,

        // Jump Instructions
        JMP_ABS = 0x4C,
        JMP_IND = 0x6C,

        // Subroutine Calls and Returns
        JSR = 0x20,
        RTS = 0x60,

        // System Interrupts
        BRK = 0x00,
        RTI = 0x40,

        // Add with Carry
        ADC_IM = 0x69,
        ADC_ZP = 0x65,
        ADC_ZP_X = 0x75,
        ADC_ABS = 0x6D,
        ADC_ABS_X = 0x7D,
        ADC_ABS_Y = 0x79,
        ADC_IND_X = 0x61,
        ADC_IND_Y = 0x71,

        // Subtract with Carry
        SBC_IM = 0xE9,
        SBC_ZP = 0xE5,
        SBC_ZP_X = 0xF5,
        SBC_ABS = 0xED,
        SBC_ABS_X = 0xFD,
        SBC_ABS_Y = 0xF9,
        SBC_IND_X = 0xE1,
        SBC_IND_Y = 0xF1,

        // Increment Memory
        INC_ZP = 0xE6,
        INC_ZP_X = 0xF6,
        INC_ABS = 0xEE,
        INC_ABS_X = 0xFE,

        // Decrement Memory
        DEC_ZP = 0xC6,
        DEC_ZP_X = 0xD6,
        DEC_ABS = 0xCE,
        DEC_ABS_X = 0xDE,

        // Arithmetic Shift Left
        ASL_ACC = 0x0A,
        ASL_ZP = 0x06,
        ASL_ZP_X = 0x16,
        ASL_ABS = 0x0E,
        ASL_ABS_X = 0x1E,

        // Logical Shift Right
        LSR_ACC = 0x4A,
        LSR_ZP = 0x46,
        LSR_ZP_X = 0x56,
        LSR_ABS = 0x4E,
        LSR_ABS_X = 0x5E,

        // Rotate Left
        ROL_ACC = 0x2A,
        ROL_ZP = 0x26,
        ROL_ZP_X = 0x36,
        ROL_ABS = 0x2E,
        ROL_ABS_X = 0x3E,

        // Rotate Right
        ROR_ACC = 0x6A,
        ROR_ZP = 0x66,
        ROR_ZP_X = 0x76,
        ROR_ABS = 0x6E,
        ROR_ABS_X = 0x7E,
    }

    enum Instructions
    {
        LDA,
    }

    public struct Clock
    {
        // Dictionary to map opcodes to their cycle counts
        public static readonly Dictionary<Opcodes, uint> OpcodeCycles = new Dictionary<Opcodes, uint>
        {
            { Opcodes.LDA_IM, 2 },      // LDA Immediate
            { Opcodes.LDA_ZP, 3 },      // LDA Zero Page
            { Opcodes.LDA_ZP_X, 4 },    // LDA Zero Page, X
            { Opcodes.LDA_ABS, 4 },     // LDA Absolute
            { Opcodes.LDA_ABS_X, 4 },   // LDA Absolute, X (add 1 cycle if page boundary crossed)
            { Opcodes.LDA_ABS_Y, 4 },   // LDA Absolute, Y (add 1 cycle if page boundary crossed)
            { Opcodes.LDA_IND_X, 6 },   // LDA Indirect, X
            { Opcodes.LDA_IND_Y, 5 },   // LDA Indirect, Y (add 1 cycle if page boundary crossed)

            { Opcodes.LDX_IM, 2 },      // LDX Immediate
            { Opcodes.LDX_ZP, 3 },      // LDX Zero Page
            { Opcodes.LDX_ZP_Y, 4 },    // LDX Zero Page, Y
            { Opcodes.LDX_ABS, 4 },     // LDX Absolute
            { Opcodes.LDX_ABS_Y, 4 },   // LDX Absolute, Y (add 1 cycle if page boundary crossed)

            { Opcodes.LDY_IM, 2 },      // LDY Immediate
            { Opcodes.LDY_ZP, 3 },      // LDY Zero Page
            { Opcodes.LDY_ZP_X, 4 },    // LDY Zero Page, X
            { Opcodes.LDY_ABS, 4 },     // LDY Absolute
            { Opcodes.LDY_ABS_X, 4 },   // LDY Absolute, X (add 1 cycle if page boundary crossed)

            { Opcodes.STA_ZP, 3 },      // STA Zero Page
            { Opcodes.STA_ZP_X, 4 },    // STA Zero Page, X
            { Opcodes.STA_ABS, 4 },     // STA Absolute
            { Opcodes.STA_ABS_X, 5 },   // STA Absolute, X
            { Opcodes.STA_ABS_Y, 5 },   // STA Absolute, Y
            { Opcodes.STA_IND_X, 6 },   // STA Indirect, X
            { Opcodes.STA_IND_Y, 6 },   // STA Indirect, Y

            { Opcodes.STX_ZP, 3 },      // STX Zero Page
            { Opcodes.STX_ZP_Y, 4 },    // STX Zero Page, Y
            { Opcodes.STX_ABS, 4 },     // STX Absolute

            { Opcodes.STY_ZP, 3 },      // STY Zero Page
            { Opcodes.STY_ZP_X, 4 },    // STY Zero Page, Y
            { Opcodes.STY_ABS, 4 },     // STY Absolute

            { Opcodes.TAX, 2 },         // TAX Implied
            { Opcodes.TAY, 2 },         // TAY Implied
            { Opcodes.TXA, 2 },         // TXA Implied
            { Opcodes.TYA, 2 },         // TYA Implied
            
            { Opcodes.TSX, 2 },         // TSX Implied           
            { Opcodes.TXS, 2 },         // TXS Implied
            { Opcodes.PHA, 3 },         // PHA Implied           
            { Opcodes.PHP, 3 },         // PHP Implied
            { Opcodes.PLA, 4 },         // PLA Implied
            { Opcodes.PLP, 4 },         // PLP Implied

            // Flag Operations
            { Opcodes.CLC, 2 },
            { Opcodes.SEC, 2 },
            { Opcodes.CLI, 2 },
            { Opcodes.SEI, 2 },
            { Opcodes.CLV, 2 },
            { Opcodes.CLD, 2 },
            { Opcodes.SED, 2 },

            // No Operation
            { Opcodes.NOP, 2 },

            // Register Increments and Decrements
            { Opcodes.INX, 2 },
            { Opcodes.DEX, 2 },
            { Opcodes.INY, 2 },
            { Opcodes.DEY, 2 },

            // Logical AND
            { Opcodes.AND_IM, 2 },
            { Opcodes.AND_ZP, 3 },
            { Opcodes.AND_ZP_X, 4 },
            { Opcodes.AND_ABS, 4 },
            { Opcodes.AND_ABS_X, 4 },
            { Opcodes.AND_ABS_Y, 4 },
            { Opcodes.AND_IND_X, 6 },
            { Opcodes.AND_IND_Y, 5 },

            // Logical Inclusive OR
            { Opcodes.ORA_IM, 2 },
            { Opcodes.ORA_ZP, 3 },
            { Opcodes.ORA_ZP_X, 4 },
            { Opcodes.ORA_ABS, 4 },
            { Opcodes.ORA_ABS_X, 4 },
            { Opcodes.ORA_ABS_Y, 4 },
            { Opcodes.ORA_IND_X, 6 },
            { Opcodes.ORA_IND_Y, 5 },

            // Logical Exclusive OR
            { Opcodes.EOR_IM, 2 },
            { Opcodes.EOR_ZP, 3 },
            { Opcodes.EOR_ZP_X, 4 },
            { Opcodes.EOR_ABS, 4 },
            { Opcodes.EOR_ABS_X, 4 },
            { Opcodes.EOR_ABS_Y, 4 },
            { Opcodes.EOR_IND_X, 6 },
            { Opcodes.EOR_IND_Y, 5 },

            // Bit Test
            { Opcodes.BIT_ZP, 3 },
            { Opcodes.BIT_ABS, 4 },

            // Compare Accumulator
            { Opcodes.CMP_IM, 2 },
            { Opcodes.CMP_ZP, 3 },
            { Opcodes.CMP_ZP_X, 4 },
            { Opcodes.CMP_ABS, 4 },
            { Opcodes.CMP_ABS_X, 4 },
            { Opcodes.CMP_ABS_Y, 4 },
            { Opcodes.CMP_IND_X, 6 },
            { Opcodes.CMP_IND_Y, 5 },

            // Compare X Register
            { Opcodes.CPX_IM, 2 },
            { Opcodes.CPX_ZP, 3 },
            { Opcodes.CPX_ABS, 4 },

            // Compare Y Register
            { Opcodes.CPY_IM, 2 },
            { Opcodes.CPY_ZP, 3 },
            { Opcodes.CPY_ABS, 4 },

            // Branch Instructions
            { Opcodes.BCC, 2 },
            { Opcodes.BCS, 2 },
            { Opcodes.BEQ, 2 },
            { Opcodes.BNE, 2 },
            { Opcodes.BMI, 2 },
            { Opcodes.BPL, 2 },
            { Opcodes.BVC, 2 },
            { Opcodes.BVS, 2 },

            // Jump Instructions
            { Opcodes.JMP_ABS, 3 },
            { Opcodes.JMP_IND, 5 },

            // Subroutine Calls and Returns
            { Opcodes.JSR, 6 },
            { Opcodes.RTS, 6 },

            // System Interrupts
            { Opcodes.BRK, 7 },
            { Opcodes.RTI, 6 },

            // Add with Carry
            { Opcodes.ADC_IM, 2 },
            { Opcodes.ADC_ZP, 3 },
            { Opcodes.ADC_ZP_X, 4 },
            { Opcodes.ADC_ABS, 4 },
            { Opcodes.ADC_ABS_X, 4 },
            { Opcodes.ADC_ABS_Y, 4 },
            { Opcodes.ADC_IND_X, 6 },
            { Opcodes.ADC_IND_Y, 5 },

            // Subtract with Carry
            { Opcodes.SBC_IM, 2 },
            { Opcodes.SBC_ZP, 3 },
            { Opcodes.SBC_ZP_X, 4 },
            { Opcodes.SBC_ABS, 4 },
            { Opcodes.SBC_ABS_X, 4 },
            { Opcodes.SBC_ABS_Y, 4 },
            { Opcodes.SBC_IND_X, 6 },
            { Opcodes.SBC_IND_Y, 5 },

            // Increment Memory
            { Opcodes.INC_ZP, 5 },
            { Opcodes.INC_ZP_X, 6 },
            { Opcodes.INC_ABS, 6 },
            { Opcodes.INC_ABS_X, 7 },

            // Decrement Memory
            { Opcodes.DEC_ZP, 5 },
            { Opcodes.DEC_ZP_X, 6 },
            { Opcodes.DEC_ABS, 6 },
            { Opcodes.DEC_ABS_X, 7 },

            // Arithmetic Shift Left
            { Opcodes.ASL_ACC, 2 },
            { Opcodes.ASL_ZP, 5 },
            { Opcodes.ASL_ZP_X, 6 },
            { Opcodes.ASL_ABS, 6 },
            { Opcodes.ASL_ABS_X, 7 },

            // Logical Shift Right
            { Opcodes.LSR_ACC, 2 },
            { Opcodes.LSR_ZP, 5 },
            { Opcodes.LSR_ZP_X, 6 },
            { Opcodes.LSR_ABS, 6 },
            { Opcodes.LSR_ABS_X, 7 },

            // Rotate Left
            { Opcodes.ROL_ACC, 2 },
            { Opcodes.ROL_ZP, 5 },
            { Opcodes.ROL_ZP_X, 6 },
            { Opcodes.ROL_ABS, 6 },
            { Opcodes.ROL_ABS_X, 7 },

            // Rotate Right
            { Opcodes.ROR_ACC, 2 },
            { Opcodes.ROR_ZP, 5 },
            { Opcodes.ROR_ZP_X, 6 },
            { Opcodes.ROR_ABS, 6 },
            { Opcodes.ROR_ABS_X, 7 },

        };
    }
}
