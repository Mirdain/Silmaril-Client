namespace Silmaril_Client.Model.Silmaril.Packets.Data.Incoming
{
    internal class Incoming_0x05A
    {
        //Emote Message
        public static List<Field> Packet { get; } =
        [
            new(){ Name = "ID",                 StartByte = 0x00, Type = DataType.bit_,      Bits = 9,                   Description = "Emote Message" },
            new(){ Name = "Size",               StartByte = 0x01, Type = DataType.bit_,      Bits = 7,   StartBit = 1,   Description = "Packet Size" },
            new(){ Name = "Sync",               StartByte = 0x02, Type = DataType.uint16_,                               Description = "Packet Sync" },
            new(){ Name = "Entity ID",          StartByte = 0x04, Type = DataType.uint32_,                               Description = "" },
            new(){ Name = "Target ID",          StartByte = 0x08, Type = DataType.uint32_,                               Description = "" },
            new(){ Name = "Entity Index",       StartByte = 0x0C, Type = DataType.uint16_,                               Description = "" },
            new(){ Name = "Target Index",       StartByte = 0x0E, Type = DataType.uint16_,                               Description = "" },
            new(){ Name = "Emote",              StartByte = 0x10, Type = DataType.uint16_,                               Description = "" },
            new(){ Name = "Parameter",          StartByte = 0x12, Type = DataType.uint16_,                               Description = "" },
            new(){ Name = "Mode",               StartByte = 0x16, Type = DataType.uint8_,                                Description = "0 - Default, 2 - Motion" },
            new(){ Name = "Trust #1 ID",        StartByte = 0x18, Type = DataType.uint32_,                               Description = "" },
            new(){ Name = "Trust #2 ID",        StartByte = 0x1C, Type = DataType.uint32_,                               Description = "" },
            new(){ Name = "Trust #3 ID",        StartByte = 0x20, Type = DataType.uint32_,                               Description = "" },
            new(){ Name = "Trust #4 ID",        StartByte = 0x24, Type = DataType.uint32_,                               Description = "" },
            new(){ Name = "Trust #5 ID",        StartByte = 0x28, Type = DataType.uint32_,                               Description = "" },
            new(){ Name = "Trust #1 Index",     StartByte = 0x2C, Type = DataType.uint16_,                               Description = "" },
            new(){ Name = "Trust #2 Index",     StartByte = 0x2E, Type = DataType.uint16_,                               Description = "" },
            new(){ Name = "Trust #3 Index",     StartByte = 0x30, Type = DataType.uint16_,                               Description = "" },
            new(){ Name = "Trust #4 Index",     StartByte = 0x32, Type = DataType.uint16_,                               Description = "" },
            new(){ Name = "Trust #5 Index",     StartByte = 0x34, Type = DataType.uint16_,                               Description = "" },
            new(){ Name = "Padding 0x036",      StartByte = 0x36, Type = DataType.uint16_,                               Description = "" },
        ];
    }
}