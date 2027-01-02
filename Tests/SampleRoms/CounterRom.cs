using LA6502.CPU;

namespace CPUTests.SampleRoms;

public static class CounterRom
{
    public const ushort StartAddress = 0x8000;

    private static readonly byte[] Program =
    {
        0xA2, 0x05,       // LDX #$05
        0xA9, 0x00,       // LDA #$00
        0x18,             // CLC
        0x69, 0x03,       // ADC #$03
        0xCA,             // DEX
        0xD0, 0xFB,       // BNE $8005
        0x8D, 0x00, 0x02, // STA $0200
        0x86, 0x01,       // STX $01
        0x4C, 0x0F, 0x80  // JMP $800F (halt loop)
    };

    public static void LoadInto(IBus bus)
    {
        for (var offset = 0; offset < Program.Length; offset++)
        {
            bus.Write((ushort)(StartAddress + offset), Program[offset]);
        }

        bus.Write(0xFFFC, (byte)(StartAddress & 0xFF));
        bus.Write(0xFFFD, (byte)(StartAddress >> 8));
    }
}
