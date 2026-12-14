namespace Silmaril_Client.Model.Silmaril.Packets.Data.Incoming
{
    internal class Incoming_0x04B
    {
        //Delivery Box
        public static List<Field> Packet { get; } =
        [
            new(){ Index = 000, Name = "ID",                 StartByte = 0x00, Type = DataType.bit_,      Bits = 9,                   Description = "Delivery Box" },
            new(){ Index = 001, Name = "Size",               StartByte = 0x01, Type = DataType.bit_,      Bits = 7,   StartBit = 1,   Description = "Packet Size" },
            new(){ Index = 002, Name = "Sync",               StartByte = 0x02, Type = DataType.uint16_,                               Description = "Packet Sync" },

            new(){ Index = 003, Name = "Command",            StartByte = 0x04, Type = DataType.uint8_,                                Description = "" },
            new(){ Index = 004, Name = "Box Number",         StartByte = 0x05, Type = DataType.int8_,                                 Description = "" },
            new(){ Index = 005, Name = "Delivery Slot",      StartByte = 0x06, Type = DataType.int8_,                                 Description = "" },
            new(){ Index = 005, Name = "Item Work Number",   StartByte = 0x07, Type = DataType.int8_,                                 Description = "" },
            new(){ Index = 006, Name = "Item Stacks",        StartByte = 0x08, Type = DataType.int32_,                                Description = "" },
            new(){ Index = 007, Name = "Result",             StartByte = 0x0C, Type = DataType.int8_,                                 Description = "" },
            new(){ Index = 008, Name = "Result Param 1",     StartByte = 0x0D, Type = DataType.int8_,                                 Description = "" },
            new(){ Index = 009, Name = "Result Param 2",     StartByte = 0x0E, Type = DataType.int8_,                                 Description = "" },
            new(){ Index = 010, Name = "Result Param 3",     StartByte = 0x0F, Type = DataType.int8_,                                 Description = "" },
            new(){ Index = 011, Name = "Represent",          StartByte = 0x10, Type = DataType.uint32_,                               Description = "" },
        ];
    }
}