using LA6502.CPU;

namespace CPUTests.SampleRoms;

public static class InterruptRom
{
    public static void LoadInto(IBus bus)
    {
        Write(bus, 0x8000, 0x58, 0xEA, 0x4C, 0x01, 0x80);   // CLI; NOP; JMP $8001
        Write(bus, 0x9000, 0xA9, 0xAA, 0x40);               // LDA #$AA; RTI
        bus.Write(0xFFFE, 0x00);
        bus.Write(0xFFFF, 0x90);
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
