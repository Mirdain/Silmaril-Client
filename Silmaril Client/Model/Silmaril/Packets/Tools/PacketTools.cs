using Silmaril_Client.Model.Applicaiton;
using Silmaril_Client.Model.Game;
using System.Buffers.Binary;
using System.Globalization;
using System.Text;

namespace Silmaril_Client.Model.Silmaril.Packets.Tools
{
    public static class PacketTools
    {
        // Used for display purposes
        public static string FormatPacket(this string message)
        {
            if (string.IsNullOrEmpty(message)) { return "00| "; }

            // Pre-calculate exact capacity to avoid StringBuilder resizing
            int lineCount = (message.Length + 31) / 32;
            int capacity = message.Length + (message.Length / 2) + (lineCount * 5);
            StringBuilder sb = new(capacity);

            sb.Append("00| ");
            int lines = 0;

            for (int i = 0; i < message.Length; i++)
            {
                sb.Append(char.ToUpperInvariant(message[i]));
                if ((i + 1) % 2 == 0 && i < message.Length - 1) { sb.Append(' '); }
                if ((i + 1) % 32 == 0 && i < message.Length - 1)
                {
                    lines++;
                    sb.Append('\n');
                    sb.Append(lines.ToString("X2"));
                    sb.Append("| ");
                }
            }
            return sb.ToString();
        }

        // Gets the value of a bit-packed message (supports up to 32 bits across byte boundaries)
        public static uint GetBitPacked(ReadOnlySpan<byte> bytes, int startBitIndex, int bitCount)
        {
            if (bitCount <= 0 || bitCount > 32) { return 0; }

            int byteIndex = startBitIndex >> 3;
            int bitOffset = startBitIndex & 7;
            int bytesNeeded = (bitOffset + bitCount + 7) >> 3;

            if (byteIndex + bytesNeeded > bytes.Length) { throw new ArgumentOutOfRangeException(nameof(startBitIndex)); }

            ulong buffer = 0;
            for (int i = 0; i < bytesNeeded; i++) { buffer |= (ulong)bytes[byteIndex + i] << (i * 8); }

            uint mask = bitCount == 32 ? uint.MaxValue : (1u << bitCount) - 1;
            return (uint)(buffer >> bitOffset) & mask;
        }

        // Gets a single bit based off index in a packet
        public static bool GetBit(ReadOnlySpan<byte> bytes, int bitIndex)
        {
            int byteIndex = bitIndex >> 3; // bitIndex / 8
            int bitPositionInByte = bitIndex & 7; // bitIndex % 8
            return (bytes[byteIndex] & (1 << bitPositionInByte)) != 0;
        }

        // Used to handle character arrays of variable length with JP and Auto-translate
        public static void GetCharArray(byte[] rawPacket, Field item, Field newField, int size)
        {
            if (rawPacket.Length < 2 || item.StartByte >= rawPacket.Length)
            {
                newField.Value = string.Empty;
                newField.Raw = string.Empty;
                return;
            }

            int idSize = BinaryPrimitives.ReadUInt16LittleEndian(rawPacket);
            int packetSize = (idSize >> 9) * 4;
            int maxBytes = Math.Min(size, Math.Min(packetSize, rawPacket.Length) - item.StartByte);

            if (maxBytes <= 0)
            {
                newField.Value = string.Empty;
                newField.Raw = string.Empty;
                return;
            }

            StringBuilder valueSb = new(maxBytes);
            StringBuilder rawSb = new(maxBytes * 3);

            for (int i = 0; i < maxBytes; i++)
            {
                int byteIndex = item.StartByte + i;

                // Check for Auto-Translate (6-byte sequence starting with 0xFD)
                if (rawPacket[byteIndex] == 0xFD && i + 5 < maxBytes)
                {
                    byte category = rawPacket[byteIndex + 1];
                    // Bytes +3 and +4 hold the 16-bit ID (Big Endian in FFXI AT blocks)
                    // Replace 0xFF padding bytes with 0x00 if applicable
                    byte hi = rawPacket[byteIndex + 3] == 0xFF ? (byte)0x00 : rawPacket[byteIndex + 3];
                    byte lo = rawPacket[byteIndex + 4] == 0xFF ? (byte)0x00 : rawPacket[byteIndex + 4];
                    int index = (hi << 8) | lo;
                    string key = index.ToString();

                    string word = category switch
                    {
                        7 or 10 => GameData.Items.TryGetValue(key, out var itemObj) ? $"<{itemObj.Name}>" : $"<Unknown Item [{index}]>",
                        9 => $"<Unknown 9 - [{index}]>",
                        19 or 21 => GameData.KeyItems.TryGetValue(key, out var keyItemObj) ? $"<{keyItemObj.Name}>" : $"<Unknown KeyItem [{index}]>",
                        _ => GameData.AutoTranslate.TryGetValue(key, out var atObj) ? $"<{atObj.Name}>" : $"<Unknown AT [{index}]>"
                    };

                    valueSb.Append(word);
                    if (rawSb.Length > 0) rawSb.Append('-');
                    rawSb.Append(BitConverter.ToString(rawPacket, byteIndex, 6));

                    i += 5;
                }
                else
                {
                    if (rawPacket[byteIndex] == 0x00) { break; }

                    // Check for 2-byte Shift-JIS character (ensure we don't read past maxBytes)
                    int charLen = (rawPacket[byteIndex] > 0x7F && i + 1 < maxBytes && rawPacket[byteIndex + 1] != 0x00) ? 2 : 1;
                    string character = Encodings.ShiftJISFF11.GetString(rawPacket, byteIndex, charLen);

                    valueSb.Append(character);
                    if (rawSb.Length > 0) rawSb.Append('-');
                    rawSb.Append(BitConverter.ToString(rawPacket, byteIndex, charLen));

                    i += charLen - 1;
                }
            }

            newField.Value = valueSb.ToString();
            newField.Raw = rawSb.ToString();
        }

        // Returns a bool array based off a byte range without intermediate allocations
        public static bool[] GetBoolArray(ReadOnlySpan<byte> rawPacket, int startIndex, int byteCount)
        {
            bool[] bools = new bool[byteCount * 8];
            int boolIdx = 0;
            for (int i = 0; i < byteCount; i++)
            {
                byte b = rawPacket[startIndex + i];
                for (int bit = 0; bit < 8; bit++) { bools[boolIdx++] = (b & (1 << bit)) != 0; }
            }
            return bools;
        }

        // Process the packet
        public static List<Field> GetValues(byte[] rawPacket, List<Field> packetFormat)
        {
            List<Field> newParsed = new(packetFormat.Count);
            ReadOnlySpan<byte> span = rawPacket;
            foreach (Field item in packetFormat)
            {
                Field newField = item.Clone();
                switch (item.Type)
                {
                    case DataType.bit_:
                        {
                            int startBitIndex = item.StartByte * 8 + item.StartBit;
                            uint value = GetBitPacked(span, startBitIndex, item.Bits);
                            newField.Value = item.Bits == 1 ? (value == 1 ? "True" : "False") : value.ToString();
                            int byteSpan = (item.StartBit + item.Bits + 7) / 8;
                            newField.Raw = BitConverter.ToString(rawPacket, item.StartByte, byteSpan);
                            break;
                        }
                    case DataType.uint8_:
                        newField.Value = span[item.StartByte].ToString();
                        newField.Raw = BitConverter.ToString(rawPacket, item.StartByte, 1);
                        break;
                    case DataType.uint16_:
                        newField.Value = BinaryPrimitives.ReadUInt16LittleEndian(span[item.StartByte..]).ToString();
                        newField.Raw = BitConverter.ToString(rawPacket, item.StartByte, 2);
                        break;
                    case DataType.uint32_:
                        newField.Value = BinaryPrimitives.ReadUInt32LittleEndian(span[item.StartByte..]).ToString();
                        newField.Raw = BitConverter.ToString(rawPacket, item.StartByte, 4);
                        break;
                    case DataType.uint64_:
                        newField.Value = BinaryPrimitives.ReadUInt64LittleEndian(span[item.StartByte..]).ToString();
                        newField.Raw = BitConverter.ToString(rawPacket, item.StartByte, 8);
                        break;
                    case DataType.uint128_:
                        newField.Value = BinaryPrimitives.ReadUInt128LittleEndian(span[item.StartByte..]).ToString();
                        newField.Raw = BitConverter.ToString(rawPacket, item.StartByte, 16);
                        break;
                    case DataType.int8_:
                        newField.Value = ((sbyte)span[item.StartByte]).ToString();
                        newField.Raw = BitConverter.ToString(rawPacket, item.StartByte, 1);
                        break;
                    case DataType.int16_:
                        newField.Value = BinaryPrimitives.ReadInt16LittleEndian(span[item.StartByte..]).ToString();
                        newField.Raw = BitConverter.ToString(rawPacket, item.StartByte, 2);
                        break;
                    case DataType.int32_:
                        newField.Value = BinaryPrimitives.ReadInt32LittleEndian(span[item.StartByte..]).ToString();
                        newField.Raw = BitConverter.ToString(rawPacket, item.StartByte, 4);
                        break;
                    case DataType.int64_:
                        newField.Value = BinaryPrimitives.ReadInt64LittleEndian(span[item.StartByte..]).ToString();
                        newField.Raw = BitConverter.ToString(rawPacket, item.StartByte, 8);
                        break;
                    case DataType.int128_:
                        newField.Value = BinaryPrimitives.ReadInt128LittleEndian(span[item.StartByte..]).ToString();
                        newField.Raw = BitConverter.ToString(rawPacket, item.StartByte, 16);
                        break;
                    case DataType.float_:
                        newField.Value = BinaryPrimitives.ReadSingleLittleEndian(span[item.StartByte..]).ToString(CultureInfo.InvariantCulture);
                        newField.Raw = BitConverter.ToString(rawPacket, item.StartByte, 4);
                        break;
                    case DataType.char_:
                        int size = rawPacket.Length - item.StartByte;
                        newField.Value = Encoding.UTF8.GetString(span.Slice(item.StartByte, size));
                        newField.Raw = BitConverter.ToString(rawPacket, item.StartByte, size);
                        break;
                    case DataType.char16_:
                        newField.Value = Encoding.UTF8.GetString(span.Slice(item.StartByte, 2));
                        newField.Raw = BitConverter.ToString(rawPacket, item.StartByte, 2);
                        break;
                    case DataType.char24_:
                        newField.Value = Encoding.UTF8.GetString(span.Slice(item.StartByte, 3));
                        newField.Raw = BitConverter.ToString(rawPacket, item.StartByte, 3);
                        break;
                    case DataType.char64_:
                        newField.Value = Encoding.UTF8.GetString(span.Slice(item.StartByte, 8));
                        newField.Raw = BitConverter.ToString(rawPacket, item.StartByte, 8);
                        break;
                    case DataType.char128_:
                        newField.Value = Encoding.UTF8.GetString(span.Slice(item.StartByte, 16));
                        newField.Raw = BitConverter.ToString(rawPacket, item.StartByte, 16);
                        break;
                    case DataType.array_15:
                        GetCharArray(rawPacket, item, newField, 15);
                        break;
                    case DataType.array_16:
                        GetCharArray(rawPacket, item, newField, 16);
                        break;
                    case DataType.array_40:
                        GetCharArray(rawPacket, item, newField, 40);
                        break;
                    case DataType.array_128:
                        GetCharArray(rawPacket, item, newField, 128);
                        break;
                    case DataType.array_150:
                        GetCharArray(rawPacket, item, newField, 150);
                        break;
                    case DataType.array_256:
                        GetCharArray(rawPacket, item, newField, 256);
                        break;
                }
                newParsed.Add(newField);
            }
            return newParsed;
        }

        // Get the size of the DataType in bytes
        public static int GetSize(DataType type) => type switch
        {
            DataType.bit_ => 0,
            DataType.int8_ or DataType.uint8_ or DataType.char_ => 1,
            DataType.int16_ or DataType.uint16_ or DataType.char16_ => 2,
            DataType.char24_ => 3,
            DataType.int32_ or DataType.uint32_ or DataType.float_ => 4,
            DataType.int64_ or DataType.uint64_ or DataType.char64_ => 8,
            DataType.array_15 => 15,
            DataType.int128_ or DataType.uint128_ or DataType.char128_ or DataType.array_16 => 16,
            DataType.array_40 => 40,
            DataType.array_128 => 128,
            DataType.array_150 => 150,
            DataType.array_256 => 256,
            _ => 0,
        };

        // Check if needs to be kept as a string
        public static bool IsString(DataType type) => type switch
        {
            DataType.char_ or DataType.char16_ or DataType.char24_ or DataType.char64_ or DataType.char128_ or
            DataType.array_15 or DataType.array_16 or DataType.array_40 or DataType.array_128 or DataType.array_150 or DataType.array_256 => true,
            _ => false,
        };

        // Returns the value converted to exact target byte length
        public static byte[] GetBytes(DataType type, object value)
        {
            if (IsString(type)) { return GetFixedLengthBytes(value.ToString() ?? string.Empty, type); }

            // Normalize string inputs to numbers before converting
            if (value is string str)
            {
                value = type switch
                {
                    DataType.float_ => float.Parse(str, CultureInfo.InvariantCulture),
                    DataType.uint64_ => ulong.Parse(str, CultureInfo.InvariantCulture),
                    DataType.int64_ => long.Parse(str, CultureInfo.InvariantCulture),
                    DataType.uint32_ => uint.Parse(str, CultureInfo.InvariantCulture),
                    _ => int.Parse(str, CultureInfo.InvariantCulture)
                };
            }
            return type switch
            {
                DataType.int8_ => [(byte)Convert.ToSByte(value)],
                DataType.uint8_ => [Convert.ToByte(value)],
                DataType.int16_ => BitConverter.GetBytes(Convert.ToInt16(value)),
                DataType.uint16_ => BitConverter.GetBytes(Convert.ToUInt16(value)),
                DataType.int32_ => BitConverter.GetBytes(Convert.ToInt32(value)),
                DataType.uint32_ => BitConverter.GetBytes(Convert.ToUInt32(value)),
                DataType.int64_ => BitConverter.GetBytes(Convert.ToInt64(value)),
                DataType.uint64_ => BitConverter.GetBytes(Convert.ToUInt64(value)),
                DataType.float_ => BitConverter.GetBytes(Convert.ToSingle(value)),
                _ => throw new ArgumentException($"Unsupported DataType: {type}")
            };
        }

        // Used to populate a fixed-length array that is a string (safely truncates if too long)
        private static byte[] GetFixedLengthBytes(string text, DataType type)
        {
            int size = GetSize(type);
            byte[] buffer = new byte[size];
            if (size == 0 || string.IsNullOrEmpty(text)) { return buffer; }
            Encodings.ShiftJISFF11.GetEncoder().Convert(text.AsSpan(), buffer.AsSpan(), flush: true, out _, out _, out _);
            return buffer;
        }

        // Packs a bitfield value safely across arbitrary byte offsets
        public static void Pack(this Packet packet, string name, int value)
        {
            Field? field = packet.Data.FirstOrDefault(x => x.Name == name);
            if (field is null || field.Type != DataType.bit_) { return; }
            for (int i = 0; i < field.Bits; i++)
            {
                int totalBitIndex = (field.StartByte * 8) + field.StartBit + i;
                int byteIndex = totalBitIndex >> 3;
                int bitInByte = totalBitIndex & 7;
                if (byteIndex >= packet.RawPacket.Length) { break; }
                bool bitIsSet = ((value >> i) & 1) != 0;
                if (bitIsSet) { packet.RawPacket[byteIndex] |= (byte)(1 << bitInByte); }
                else { packet.RawPacket[byteIndex] &= (byte)~(1 << bitInByte); }
            }
        }

        // Packs a value into a target container at a specific offset
        public static ushort PackBits(int current, int value, int offset, int length)
        {
            int mask = (1 << length) - 1;
            int insertBits = (value & mask) << offset;
            int clearMask = ~(mask << offset);
            return (ushort)((current & clearMask) | insertBits);
        }

        // Updates a Field specified with the value provided
        public static void Set(this Packet packet, string name, object value)
        {
            Field? field = packet.Data.FirstOrDefault(x => x.Name == name);
            if (field is null || field.Type == DataType.bit_) { return; }
            if (field.Type == DataType.char_)
            {
                byte[] strBytes = Encoding.UTF8.GetBytes(value.ToString() ?? string.Empty);
                int copyLen = Math.Min(strBytes.Length, packet.RawPacket.Length - field.StartByte);
                Array.Copy(strBytes, 0, packet.RawPacket, field.StartByte, copyLen);
                return;
            }
            byte[] bytes = GetBytes(field.Type, value);
            Array.Copy(bytes, 0, packet.RawPacket, field.StartByte, bytes.Length);
        }

        // Update the rest of the packet for display purposes
        public static void Update(this Packet packet, Player? player)
        {
            packet.Data = GetValues(packet.RawPacket, packet.Data);
            if (player is null) { return; }
        }
    }
}