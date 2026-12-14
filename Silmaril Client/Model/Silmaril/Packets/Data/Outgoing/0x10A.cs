namespace Silmaril_Client.Model.Silmaril.Packets.Data.Outgoing
{
    internal class Outgoing_0x10A
    {
        //Set Price in Bazzar
        public static List<Field> Packet { get; } =
        [
            new(){ Name = "ID",                 StartByte = 0x00, Type = DataType.bit_,      Bits = 9,                   Description = "Set Price in Bazzar" },
            new(){ Name = "Size",               StartByte = 0x01, Type = DataType.bit_,      Bits = 7,   StartBit = 1,   Description = "Packet Size" },
            new(){ Name = "Sync",               StartByte = 0x02, Type = DataType.uint16_,                               Description = "Packet Sync" },

            new(){ Name = "Item Index",         StartByte = 0x04, Type = DataType.uint8_,                                Description = "Unique Server ID" },
            new(){ Name = "Price",              StartByte = 0x08, Type = DataType.uint32_,                               Description = "Zone Index" },
        ];
    }
}