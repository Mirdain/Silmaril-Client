namespace Silmaril_Client.Model.Silmaril.Packets.Data.Outgoing
{
    internal class Outgoing_0x0DB
    {
        //Update Configuration Settings
        public static List<Field> Packet { get; } =
        [
            new(){ Name = "ID",                 StartByte = 0x00, Type = DataType.bit_,      Bits = 9,                   Description = "Update Configuration Settings"  },
            new(){ Name = "Size",               StartByte = 0x01, Type = DataType.bit_,      Bits = 7,   StartBit = 1,   Description = "Packet Size" },
            new(){ Name = "Sync",               StartByte = 0x02, Type = DataType.uint16_,                               Description = "Packet Sync" },
            new(){ Name = "Kind",               StartByte = 0x06, Type = DataType.uint8_,                                Description = "0 - Search Language, 1 - Party Language" },
            new(){ Name = "System Config 1",    StartByte = 0x08, Type = DataType.uint32_,                               Description = "First Config Array" },
            new(){ Name = "System Config 2",    StartByte = 0x0C, Type = DataType.uint32_,                               Description = "Second Config Array" },
            new(){ Name = "System Config 3",    StartByte = 0x10, Type = DataType.uint32_,                               Description = "Third Config Array" },
            new(){ Name = "Language",           StartByte = 0x24, Type = DataType.uint32_,                               Description = "1-JP, 2-EN, 4-GER, 8-FR, 10-OTHER" },
        ];
    }
}