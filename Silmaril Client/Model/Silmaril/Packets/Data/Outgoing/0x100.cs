namespace Silmaril_Client.Model.Silmaril.Packets.Data.Outgoing
{
    internal class Outgoing_0x100
    {
        //Job Change
        public static List<Field> Packet { get; } =
        [
            new(){ Name = "ID",                 StartByte = 0x00, Type = DataType.bit_,      Bits = 9,                   Description = "Job Change" },
            new(){ Name = "Size",               StartByte = 0x01, Type = DataType.bit_,      Bits = 7,   StartBit = 1,   Description = "Packet Size" },
            new(){ Name = "Sync",               StartByte = 0x02, Type = DataType.uint16_,                               Description = "Packet Sync" },

            new(){ Name = "Main Job Index",     StartByte = 0x04, Type = DataType.uint8_,                                Description = "" },
            new(){ Name = "Support Job Index",  StartByte = 0x05, Type = DataType.uint8_,                                Description = "" },
        ];
    }
}