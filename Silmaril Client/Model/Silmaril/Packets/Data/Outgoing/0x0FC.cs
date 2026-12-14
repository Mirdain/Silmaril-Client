namespace Silmaril_Client.Model.Silmaril.Packets.Data.Outgoing
{
    internal class Outgoing_0x0FC
    {
        //Mog House Plants
        public static List<Field> Packet { get; } =
        [
            new(){ Name = "ID",                 StartByte = 0x00, Type = DataType.bit_,      Bits = 9,                   Description = "Mog House Plants" },
            new(){ Name = "Size",               StartByte = 0x01, Type = DataType.bit_,      Bits = 7,   StartBit = 1,   Description = "Packet Size" },
            new(){ Name = "Sync",               StartByte = 0x02, Type = DataType.uint16_,                               Description = "Packet Sync" },

            new(){ Name = "Plant Item Number",  StartByte = 0x04, Type = DataType.uint16_,                               Description = "" },
            new(){ Name = "Add Item Number",    StartByte = 0x06, Type = DataType.uint16_,                               Description = "" },
            new(){ Name = "Plant Item Index",   StartByte = 0x08, Type = DataType.uint8_,                                Description = "" },
            new(){ Name = "Add Item Index",     StartByte = 0x09, Type = DataType.uint8_,                                Description = "" },
            new(){ Name = "Plant Category",     StartByte = 0x0A, Type = DataType.uint8_,                                Description = "" },
            new(){ Name = "Add Category",       StartByte = 0x0B, Type = DataType.uint8_,                                Description = "" },
        ];
    }
}