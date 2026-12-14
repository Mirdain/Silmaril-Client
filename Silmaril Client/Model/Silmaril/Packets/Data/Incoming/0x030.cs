namespace Silmaril_Client.Model.Silmaril.Packets.Data.Incoming
{
    internal class Incoming_0x030
    {
        //Synth Animation
        public static List<Field> Packet { get; } =
        [
            new(){ Name = "ID",                 StartByte = 0x00, Type = DataType.bit_,      Bits = 9,                   Description = "Synth Animation" },
            new(){ Name = "Size",               StartByte = 0x01, Type = DataType.bit_,      Bits = 7,   StartBit = 1,   Description = "Packet Size" },
            new(){ Name = "Sync",               StartByte = 0x02, Type = DataType.uint16_,                               Description = "Packet Sync" },
            new(){ Name = "Player ID",          StartByte = 0x04, Type = DataType.uint32_,                               Description = "" },
            new(){ Name = "Player Index",       StartByte = 0x08, Type = DataType.uint16_,                               Description = "" },
            new(){ Name = "Effect",             StartByte = 0x0A, Type = DataType.uint16_,                               Description = "" },
            new(){ Name = "Param",              StartByte = 0x0C, Type = DataType.uint8_,                                Description = "" },
            new(){ Name = "Animation",          StartByte = 0x0D, Type = DataType.uint8_,                                Description = "" },
            new(){ Name = "Timer",              StartByte = 0x0E, Type = DataType.uint16_,                               Description = "" },
        ];
    }
}