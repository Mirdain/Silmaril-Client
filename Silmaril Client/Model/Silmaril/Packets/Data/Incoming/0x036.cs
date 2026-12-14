namespace Silmaril_Client.Model.Silmaril.Packets.Data.Incoming
{
    internal class Incoming_0x036
    {
        //NPC Dialog
        public static List<Field> Packet { get; } =
        [
            new(){ Name = "ID",                 StartByte = 0x00, Type = DataType.bit_,      Bits = 9,                   Description = "NPC Dialog" },
            new(){ Name = "Size",               StartByte = 0x01, Type = DataType.bit_,      Bits = 7,   StartBit = 1,   Description = "Packet Size" },
            new(){ Name = "Sync",               StartByte = 0x02, Type = DataType.uint16_,                               Description = "Packet Sync" },

            new(){ Name = "NPC ID",             StartByte = 0x04, Type = DataType.uint32_,                               Description = "" },
            new(){ Name = "NPC Index",          StartByte = 0x08, Type = DataType.uint16_,                               Description = "" },
            new(){ Name = "Message Number",     StartByte = 0x0A, Type = DataType.uint16_,                               Description = "" },
            new(){ Name = "Type",               StartByte = 0x0C, Type = DataType.uint8_,                                Description = "Chat Mode" },
        ];
    }
}