namespace Silmaril_Client.Model.Silmaril.Packets.Data.Incoming
{
    internal class Incoming_0x063
    {
        // Multiple Purpose
        public static List<Field> Packet { get; } =
        [
            new() { Name = "ID", StartByte = 0x00, Type = DataType.bit_, Bits = 9, Description = "Multi-Purpose Packet" },
            new() { Name = "Size", StartByte = 0x01, Type = DataType.bit_, Bits = 7, StartBit = 1, Description = "Packet Size" },
            new() { Name = "Sync", StartByte = 0x02, Type = DataType.uint16_, Description = "Packet Sync" },
            new() { Name = "Type", StartByte = 0x04, Type = DataType.uint16_, Description = "Type of the packet" },
        ];

        // Type: 0x02 - Merit / Limit Point Information
        public static List<Field> Merit { get; } =
        [
            new() { Name = "Limit Points", StartByte = 0x08, Type = DataType.uint16_, Description = "" },
            new() { Name = "Merit Points", StartByte = 0x0A, Type = DataType.bit_, Bits = 7, Description = "" },
            new() { Name = "Assimilation", StartByte = 0x0A, Type = DataType.bit_, Bits = 6, StartBit = 7, Description = "Bonus Blue Magic Points" },
            new() { Name = "Limit Breaker", StartByte = 0x0A, Type = DataType.bit_, Bits = 1, StartBit = 13, Description = "Level >=75 and have KI" },
            new() { Name = "EXP Capped", StartByte = 0x0A, Type = DataType.bit_, Bits = 1, StartBit = 14, Description = "" },
            new() { Name = "Limit Point Mode", StartByte = 0x0A, Type = DataType.bit_, Bits = 1, StartBit = 15, Description = "" },
            new() { Name = "Max Merit Points", StartByte = 0x0C, Type = DataType.uint16_, Description = "" },
        ];

        // Type: 0x03 - Monstrosity Information (1)
        public static List<Field> Monstrosity_1 { get; } =
        [
            new() { Name = "Item and Race", StartByte = 0x08, Type = DataType.uint32_, Description = "Multi-purpose value" },
            new() { Name = "Monstrosity Rank", StartByte = 0x0C, Type = DataType.uint8_, Description = "00 = Mon, 01 = NM, 02 = HNM" },
            new() { Name = "Infamy", StartByte = 0x12, Type = DataType.uint16_, Description = "The current amount of infamy." },
            new() { Name = "Prestige", StartByte = 0x14, Type = DataType.uint32_, Description = "The current amount of prestige." },
        ];

        // Type: 0x04 - Monstrosity Information (2)
        public static List<Field> Monstrosity_2 { get; } =
        [
            new() { Name = "Slime Level", StartByte = 0x86, Type = DataType.uint8_, Description = "" },
            new() { Name = "Spriggan Level", StartByte = 0x87, Type = DataType.uint8_, Description = "" },
        ];

        // Type: 0x05 - Job Point Information
        public static List<Field> Job_Point { get; } =
        [
            new() { Name = "Capacity Points", StartByte = 0x06, Type = DataType.uint16_, Description = "" },
            new() { Name = "Current Points", StartByte = 0x08, Type = DataType.uint16_, Description = "" },
            new() { Name = "Points Spent", StartByte = 0x0A, Type = DataType.uint16_, Description = "" },
        ];

        // Type: 0x06 - Homepoint Bit Masks
        public static List<Field> Home_Point { get; } = [];

        // Type: 0x07 - Unity Information
        public static List<Field> Unity { get; } = [];

        // Type: 0x09 - Status Icons (Handled dynamically)
        public static List<Field> Status { get; } = [];
    }
}