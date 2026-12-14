namespace Silmaril_Client.Model.Silmaril.Packets.Data.Outgoing
{
    internal class Outgoing_0x0DD
    {
        //Inspecting Entity
        public static List<Field> Packet { get; } =
        [
            new(){ Name = "ID",                 StartByte = 0x00, Type = DataType.bit_,      Bits = 9,                   Description = "Inspecting Entity" },
            new(){ Name = "Size",               StartByte = 0x01, Type = DataType.bit_,      Bits = 7,   StartBit = 1,   Description = "Packet Size" },
            new(){ Name = "Sync",               StartByte = 0x02, Type = DataType.uint16_,                               Description = "Packet Sync" },
            new(){ Name = "Entity ID",          StartByte = 0x04, Type = DataType.uint32_,                               Description = "" },
            new(){ Name = "Entity Index",       StartByte = 0x08, Type = DataType.uint32_,                               Description = "" },
            new(){ Name = "Kind",               StartByte = 0x0C, Type = DataType.uint8_,                                Description = "0 = /check, 1 = /checkname, 2 = /checkparam" },
        ];
    }
}