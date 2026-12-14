namespace Silmaril_Client.Model.Silmaril.Packets.Data.Incoming
{
    internal class Incoming_0x05B
    {
        //Entity Spawn
        public static List<Field> Packet { get; } =
        [
            new(){ Name = "ID",                 StartByte = 0x00, Type = DataType.bit_,      Bits = 9,                   Description = "Entity Spawn" },
            new(){ Name = "Size",               StartByte = 0x01, Type = DataType.bit_,      Bits = 7,   StartBit = 1,   Description = "Packet Size" },
            new(){ Name = "Sync",               StartByte = 0x02, Type = DataType.uint16_,                               Description = "Packet Sync" },

            new(){ Name = "X",                  StartByte = 0x04, Type = DataType.float_,                                Description = "" },
            new(){ Name = "Y",                  StartByte = 0x08, Type = DataType.float_,                                Description = "" },
            new(){ Name = "Z",                  StartByte = 0x0C, Type = DataType.float_,                                Description = "" },

            new(){ Name = "Entity ID",          StartByte = 0x10, Type = DataType.uint32_,                               Description = "" },
            new(){ Name = "Entity Index",       StartByte = 0x14, Type = DataType.uint16_,                               Description = "" },
            new(){ Name = "Mode",               StartByte = 0x16, Type = DataType.uint8_,                                Description = "0 - Treasure Chests/NPC, 3 - Enemy" },
            new(){ Name = "Direction",          StartByte = 0x17, Type = DataType.uint8_,                                Description = "" },
            new(){ Name = "Padding 0x018",      StartByte = 0x18, Type = DataType.uint32_,                               Description = "" },
        ];
    }
}