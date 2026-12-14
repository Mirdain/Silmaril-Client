namespace Silmaril_Client.Model.Silmaril.Packets.Data.Outgoing
{
    internal class Outgoing_0x04D
    {
        //Delivery Box
        public static List<Field> Packet { get; } =
        [
            new(){ Name = "ID",                 StartByte = 0x00, Type = DataType.bit_,      Bits = 9,                   Description = "Delivery Box"  },
            new(){ Name = "Size",               StartByte = 0x01, Type = DataType.bit_,      Bits = 7,   StartBit = 1,   Description = "Packet Size" },
            new(){ Name = "Sync",               StartByte = 0x02, Type = DataType.uint16_,                               Description = "Packet Sync" },
            new(){ Name = "Command",            StartByte = 0x04, Type = DataType.uint8_,                                Description = "The fragment command." },
            new(){ Name = "Delivery Box Type",  StartByte = 0x05, Type = DataType.int8_,                                 Description = "1 - Incoming, 2 - Outgoing" },
            new(){ Name = "Box Slot",           StartByte = 0x06, Type = DataType.int8_,                                 Description = "Slot in the Delivery Box" },
            new(){ Name = "Item ID",            StartByte = 0x07, Type = DataType.int8_,                                 Description = "Item ID" },
            new(){ Name = "Item Count",         StartByte = 0x08, Type = DataType.int32_,                                Description = "Item Count" },
            new(){ Name = "Result",             StartByte = 0x0C, Type = DataType.int8_,                                 Description = "The command result." },
            new(){ Name = "Result Parameter 1", StartByte = 0x0D, Type = DataType.int8_,                                 Description = "The result parameter. (1)" },
            new(){ Name = "Result Parameter 2", StartByte = 0x0E, Type = DataType.int8_,                                 Description = "The result parameter. (2)" },
            new(){ Name = "Result Parameter 3", StartByte = 0x0F, Type = DataType.int8_,                                 Description = "The result parameter. (3)" },
            new(){ Name = "Character Name",     StartByte = 0x10, Type = DataType.char128_,                              Description = "Character Name" },
        ];
    }
}