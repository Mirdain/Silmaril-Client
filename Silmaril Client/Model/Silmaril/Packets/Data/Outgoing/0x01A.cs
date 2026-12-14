namespace Silmaril_Client.Model.Silmaril.Packets.Data.Outgoing
{
    internal class Outgoing_0x01A
    {
        //Player Action Packet
        public static List<Field> Packet { get; } =
        [
            new(){ Name = "ID",                 StartByte = 0x00, Type = DataType.bit_,      Bits = 9,                   Description = "Player Action Packet" },
            new(){ Name = "Size",               StartByte = 0x01, Type = DataType.bit_,      Bits = 7,   StartBit = 1,   Description = "Packet Size" },
            new(){ Name = "Sync",               StartByte = 0x02, Type = DataType.uint16_,                               Description = "Packet Sync" },
            new(){ Name = "Target ID",          StartByte = 0x04, Type = DataType.uint32_,                               Description = "The Target ID of the action" },
            new(){ Name = "Target Index",       StartByte = 0x08, Type = DataType.uint16_,                               Description = "The Target Index of the action" },
            new(){ Name = "Category",           StartByte = 0x0A, Type = DataType.uint16_,                               Description = "The Category of the action" },
            new(){ Name = "Param 1",            StartByte = 0x0C, Type = DataType.uint32_,                               Description = "The Parameter of the action" },
            new(){ Name = "Param 2",            StartByte = 0x10, Type = DataType.float_,                                Description = "X offset of the Luopan" },
            new(){ Name = "Param 3",            StartByte = 0x14, Type = DataType.float_,                                Description = "Z offset of the Luopan" },
            new(){ Name = "Param 4",            StartByte = 0x18, Type = DataType.float_,                                Description = "Y offset of the Luopan" },
        ];
    }
}