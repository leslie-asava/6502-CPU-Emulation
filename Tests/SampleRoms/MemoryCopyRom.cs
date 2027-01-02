using LA6502.CPU;

namespace CPUTests.SampleRoms;

public static class MemoryCopyRom
{
    public static void LoadInto(IBus bus)
    {
        Write(bus, 0x8000,
            0xA2, 0x00,       // LDX #$00
            0xBD, 0x00, 0x03, // LDA $0300,X
            0x9D, 0x00, 0x04, // STA $0400,X
            0xE8,             // INX
            0xE0, 0x03,       // CPX #$03
            0xD0, 0xF5,       // BNE $8002
            0x4C, 0x0D, 0x80);// JMP $800D
        bus.Write(0x0300, 0x11);
        bus.Write(0x0301, 0x22);
        bus.Write(0x0302, 0x33);
        SetResetVector(bus, 0x8000);
    }

    private static void Write(IBus bus, ushort address, params byte[] bytes)
    {
        for (var offset = 0; offset < bytes.Length; offset++)
        {
            bus.Write((ushort)(address + offset), bytes[offset]);
        }
    }

    private static void SetResetVector(IBus bus, ushort address)
    {
        bus.Write(0xFFFC, (byte)address);
        bus.Write(0xFFFD, (byte)(address >> 8));
    }
}
