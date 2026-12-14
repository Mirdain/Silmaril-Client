namespace Silmaril_Client.Model.Silmaril.Packets.Data.Outgoing
{
    internal class Outgoing_0x05C
    {
        //Warp Request
        public static List<Field> Packet { get; } =
        [
            new(){ Name = "ID",                 StartByte = 0x00, Type = DataType.bit_,      Bits = 9,                   Description = "Warp Request" },
            new(){ Name = "Size",               StartByte = 0x01, Type = DataType.bit_,      Bits = 7,   StartBit = 1,   Description = "Packet Size" },
            new(){ Name = "Sync",               StartByte = 0x02, Type = DataType.uint16_,                               Description = "Packet Sync" },
            new(){ Name = "X",                  StartByte = 0x04, Type = DataType.float_,                                Description = "Local Client X position" },
            new(){ Name = "Y",                  StartByte = 0x08, Type = DataType.float_,                                Description = "Local Client Y position" },
            new(){ Name = "Z",                  StartByte = 0x0C, Type = DataType.float_,                                Description = "Local Client Z position" },
            new(){ Name = "NPC ID",             StartByte = 0x10, Type = DataType.uint32_,                               Description = "Normally server ID of the NPC" },
            new(){ Name = "End Parameter",      StartByte = 0x14, Type = DataType.uint32_,                               Description = "The event end parameter." },
            new(){ Name = "Event Number",       StartByte = 0x18, Type = DataType.uint16_,                               Description = "Normally the Zone ID" },
            new(){ Name = "Event Parameter",    StartByte = 0x1A, Type = DataType.uint16_,                               Description = "Menu ID" },
            new(){ Name = "NPC Index",          StartByte = 0x1C, Type = DataType.uint16_,                               Description = "Normally NPC Zone index" },
            new(){ Name = "Mode",               StartByte = 0x1E, Type = DataType.uint8_,                                Description = "The packet mode (Always 1)." },
            new(){ Name = "Direction",          StartByte = 0x1F, Type = DataType.uint8_,                                Description = "Player Direction after warping." },
        ];
    }
}