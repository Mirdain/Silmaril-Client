namespace Silmaril_Client.Model.Silmaril.Packets.Data.Outgoing
{
    internal class Outgoing_0x02B
    {
        //Translate Item
        public static List<Field> Packet { get; } =
        [
            new(){ Name = "ID",                 StartByte = 0x00, Type = DataType.bit_,      Bits = 9,                   Description = "Translate Item"  },
            new(){ Name = "Size",               StartByte = 0x01, Type = DataType.bit_,      Bits = 7,   StartBit = 1,   Description = "Packet Size" },
            new(){ Name = "Sync",               StartByte = 0x02, Type = DataType.uint16_,                               Description = "Packet Sync" },
            new(){ Name = "Starting Language",  StartByte = 0x04, Type = DataType.uint8_,                                Description = "0 - JP, 1 - EN" },
            new(){ Name = "Ending Language",    StartByte = 0x05, Type = DataType.uint8_,                                Description = "0 - JP, 1 - EN" },
            new(){ Name = "Phrase",             StartByte = 0x08, Type = DataType.char64_,                               Description = "Phrase to translate" },
        ];
    }
}
