namespace Silmaril_Client.Model.Silmaril.Packets.Data.Outgoing
{
    internal class Outgoing_0x0E0
    {
        //Search Message
        public static List<Field> Packet { get; } =
        [
            new(){ Name = "ID",                 StartByte = 0x00, Type = DataType.bit_,      Bits = 9,                   Description = "Search Message" },
            new(){ Name = "Size",               StartByte = 0x01, Type = DataType.bit_,      Bits = 7,   StartBit = 1,   Description = "Packet Size" },
            new(){ Name = "Sync",               StartByte = 0x02, Type = DataType.uint16_,                               Description = "Packet Sync" },

            new(){ Name = "Search Message 1",   StartByte = 0x04, Type = DataType.array_40,                              Description = "The search message." },
            new(){ Name = "Search Message 2",   StartByte = 0x2C, Type = DataType.array_40,                              Description = "The search message." },
            new(){ Name = "Search Message 3",   StartByte = 0x54, Type = DataType.array_40,                              Description = "The search message." },

            new(){ Name = "Install Time",       StartByte = 0x84, Type = DataType.uint32_,                               Description = "Install Time" },
            new(){ Name = "Platform",           StartByte = 0x88, Type = DataType.uint32_,                               Description = "The client platform tag." },
            new(){ Name = "Server Expansions",  StartByte = 0x8C, Type = DataType.uint32_,                               Description = "List of Expansions on server (Bit packed)" },
            new(){ Name = "Client Expansions",  StartByte = 0x90, Type = DataType.uint32_,                               Description = "List of Expansions on client (Bit packed)" },
            new(){ Name = "Message Type",       StartByte = 0x94, Type = DataType.uint32_,                               Description = "Type of Search" },
        ];
    }
}