namespace Silmaril_Client.Model.Silmaril.Packets.Tools
{
    internal class BitMask
    {
        public static bool[] UInt32(uint value)
        {
            // A uint has 32 bits.
            bool[] bits = new bool[32];
            if (value > 0)
            {
                for (int i = 0; i < 32; i++)
                {
                    // Create a mask to isolate the i-th bit.
                    // (1U << i) creates a uint with only the i-th bit set to 1.
                    uint mask = 1U << i;

                    // Perform a bitwise AND operation with the value and the mask.
                    // If the result is non-zero, the bit at that position is set (true).
                    // Otherwise, it is not set (false).
                    bits[i] = (value & mask) != 0;
                }
            }
            return bits;
        }
        public static bool[] Int32(int value)
        {
            bool[] bits = new bool[31];
            if (value > 0)
            {
                for (int i = 0; i < 31; i++)
                {
                    int mask = 1 << i;
                    bits[i] = (value & mask) != 0;
                }
            }
            return bits;
        }
        public static bool[] UInt16(ushort value)
        {
            bool[] bits = new bool[16];
            if (value > 0)
            {
                for (int i = 0; i < 16; i++)
                {
                    ushort mask = (ushort)(1 << i);
                    bits[i] = (value & mask) != 0;
                }
            }
            return bits;
        }
        public static bool[] Int16(short value)
        {
            bool[] bits = new bool[15];
            if (value > 0)
            {
                for (int i = 0; i < 15; i++)
                {
                    short mask = (short)(1 << i);
                    bits[i] = (value & mask) != 0;
                }
            }
            return bits;
        }
        public static bool[] UInt8(byte value)
        {
            bool[] bits = new bool[8];
            if (value > 0)
            {
                for (int i = 0; i < 8; i++)
                {
                    byte mask = (byte)(1 << i);
                    bits[i] = (value & mask) != 0;
                }
            }
            return bits;
        }
        public static bool[] Int8(sbyte value)
        {
            bool[] bits = new bool[7];
            if (value > 0)
            {
                for (int i = 0; i < 7; i++)
                {
                    sbyte mask = (sbyte)(1 << i);
                    bits[i] = (value & mask) != 0;
                }
            }
            return bits;
        }
    }
}
