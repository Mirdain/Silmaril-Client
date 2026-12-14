namespace Silmaril_Client.Model.Silmaril.Packets.Data.Incoming
{
    internal class Incoming_0x052
    {
        //Client Current State
        public static List<Field> Packet { get; } =
        [
            new(){ Name = "ID",                 StartByte = 0x00, Type = DataType.bit_,      Bits = 9,                   Description = "Client Current State" },
            new(){ Name = "Size",               StartByte = 0x01, Type = DataType.bit_,      Bits = 7,   StartBit = 1,   Description = "Packet Size" },
            new(){ Name = "Sync",               StartByte = 0x02, Type = DataType.uint16_,                               Description = "Packet Sync" },
            new(){ Name = "User Control Mode",  StartByte = 0x04, Type = DataType.uint8_,                                Description = "0-Stnd, 1-Pending, 2-Cancel, 3-String, 4-Fishing" },
            new(){ Name = "Event Parameter",    StartByte = 0x05, Type = DataType.uint16_,                               Description = "" },
            new(){ Name = "Padding 0x07",       StartByte = 0x07, Type = DataType.uint8_,                                Description = "" },
        ];
    }
}