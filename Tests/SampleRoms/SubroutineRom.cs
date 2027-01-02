using LA6502.CPU;

namespace CPUTests.SampleRoms;

public static class SubroutineRom
{
    public static void LoadInto(IBus bus)
    {
        Write(bus, 0x8000, 0x20, 0x10, 0x80); // JSR $8010
        Write(bus, 0x8003, 0x8D, 0x00, 0x02); // STA $0200
        Write(bus, 0x8006, 0x4C, 0x06, 0x80); // JMP $8006
        Write(bus, 0x8010, 0xA9, 0x42, 0x60); // LDA #$42; RTS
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
