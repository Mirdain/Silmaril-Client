namespace Silmaril_Client.Model.Silmaril.Packets.Data.Incoming
{
    internal class Incoming_0x075
    {
        //Progress Bar
        public static List<Field> Packet { get; } =
        [
            new(){ Index = 00, Name = "ID",                 StartByte = 0x00, Type = DataType.bit_,      Bits = 9,                   Description = "Progress Bar" },
            new(){ Index = 01, Name = "Size",               StartByte = 0x01, Type = DataType.bit_,      Bits = 7,   StartBit = 1,   Description = "Packet Size" },
            new(){ Index = 02, Name = "Sync",               StartByte = 0x02, Type = DataType.uint16_,                               Description = "Packet Sync" },
            new(){ Index = 03, Name = "Mode",               StartByte = 0x04, Type = DataType.uint32_,                               Description = "" },
            new(){ Index = 04, Name = "Time Stamp",         StartByte = 0x08, Type = DataType.uint32_,                               Description = "" },
            new(){ Index = 05, Name = "Duration",           StartByte = 0x0C, Type = DataType.uint32_,                               Description = "" },
            new(){ Index = 06, Name = "Warning Time",       StartByte = 0x10, Type = DataType.uint32_,                               Description = "" },
            new(){ Index = 07, Name = "X Fence",            StartByte = 0x14, Type = DataType.int32_,                                Description = "" },
            new(){ Index = 08, Name = "Y Fence",            StartByte = 0x18, Type = DataType.int32_,                                Description = "" },
            new(){ Index = 09, Name = "Fence Radius",       StartByte = 0x1C, Type = DataType.uint32_,                               Description = "" },
            new(){ Index = 10, Name = "Fence Rotation",     StartByte = 0x20, Type = DataType.uint32_,                               Description = "" },
            new(){ Index = 11, Name = "Flags",              StartByte = 0x24, Type = DataType.uint8_,                                Description = "" },
            new(){ Index = 12, Name = "Fence Color",        StartByte = 0x25, Type = DataType.uint8_,                                Description = "0 - Orage/Red, 1 - Blue" },
        ];

        //Mode 0x1000
        public static List<Field> Mode1 { get; } =
        [
            new(){ Index = 13, Name = "Marchland Score",        StartByte = 0x28, Type = DataType.int32_,                                Description = "" },
            new(){ Index = 14, Name = "Stronghold Score",       StartByte = 0x2C, Type = DataType.int32_,                                Description = "" },
            new(){ Index = 15, Name = "Marchland Progress",     StartByte = 0x30, Type = DataType.uint32_,                               Description = "" },
            new(){ Index = 16, Name = "Marchland Progress Max", StartByte = 0x34, Type = DataType.uint32_,                               Description = "" },
            new(){ Index = 17, Name = "Stronghold Progress",    StartByte = 0x38, Type = DataType.uint32_,                               Description = "" },
            new(){ Index = 18, Name = "Stronghold Progress Max",StartByte = 0x3C, Type = DataType.uint32_,                               Description = "" },
            new(){ Index = 19, Name = "Marchland Name",         StartByte = 0x40, Type = DataType.uint32_,                               Description = "" },
            new(){ Index = 20, Name = "Stronghold Name",        StartByte = 0x44, Type = DataType.uint32_,                               Description = "" },
        ];

        //Mode 0xFFFF
        public static List<Field> Mode2 { get; } =
        [
            new(){ Index = 13, Name = "Progress 1 Value",       StartByte = 0x28, Type = DataType.uint32_,                                Description = "" },
            new(){ Index = 14, Name = "Progress 1 Name",        StartByte = 0x2C, Type = DataType.array_16,                               Description = "" },
            new(){ Index = 15, Name = "Progress 2 Value",       StartByte = 0x3C, Type = DataType.uint32_,                                Description = "" },
            new(){ Index = 16, Name = "Progress 2 Name",        StartByte = 0x40, Type = DataType.array_16,                               Description = "" },
            new(){ Index = 17, Name = "Progress 3 Value",       StartByte = 0x50, Type = DataType.uint32_,                                Description = "" },
            new(){ Index = 18, Name = "Progress 3 Name",        StartByte = 0x54, Type = DataType.array_16,                               Description = "" },
            new(){ Index = 19, Name = "Progress 4 Value",       StartByte = 0x64, Type = DataType.uint32_,                                Description = "" },
            new(){ Index = 20, Name = "Progress 4 Name",        StartByte = 0x68, Type = DataType.array_16,                               Description = "" },
            new(){ Index = 21, Name = "Progress 5 Value",       StartByte = 0x78, Type = DataType.uint32_,                                Description = "" },
            new(){ Index = 22, Name = "Progress 5 Name",        StartByte = 0x7C, Type = DataType.array_16,                               Description = "" },
            new(){ Index = 23, Name = "Progress 6 Value",       StartByte = 0x8C, Type = DataType.uint32_,                                Description = "" },
            new(){ Index = 24, Name = "Progress 6 Name",        StartByte = 0x90, Type = DataType.array_16,                               Description = "" },
        ];
    }
}