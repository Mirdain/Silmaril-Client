namespace Silmaril_Client.Model.Silmaril.Packets.Data.Outgoing
{
    internal class Outgoing_0x110
    {
        //Fishing Mini-Game
        public static List<Field> Packet { get; } =
        [
            new(){ Name = "ID",                 StartByte = 0x00, Type = DataType.bit_,      Bits = 9,                   Description = "Fishing Mini-Game" },
            new(){ Name = "Size",               StartByte = 0x01, Type = DataType.bit_,      Bits = 7,   StartBit = 1,   Description = "Packet Size" },
            new(){ Name = "Sync",               StartByte = 0x02, Type = DataType.uint16_,                               Description = "Packet Sync" },

            new(){ Name = "Player ID",          StartByte = 0x04, Type = DataType.uint32_,                               Description = "" },
            new(){ Name = "Fish HP",            StartByte = 0x08, Type = DataType.int32_,                                Description = "200 - Release, 0 - Casting or Stop" },
            new(){ Name = "Player Index",       StartByte = 0x0C, Type = DataType.uint16_,                               Description = "" },
            new(){ Name = "Action",             StartByte = 0x0E, Type = DataType.int8_,                                 Description = "2 - Cast, 3 - Catch/Release, 4 - Stop" },
            new(){ Name = "Catch Key",          StartByte = 0x10, Type = DataType.int32_,                                Description = "" },
        ];
    }
}