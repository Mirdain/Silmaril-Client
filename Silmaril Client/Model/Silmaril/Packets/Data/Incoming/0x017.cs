namespace Silmaril_Client.Model.Silmaril.Packets.Data.Incoming
{
    internal class Incoming_0x017
    {
        //Message Type
        private static Dictionary<int, string> MessageType { get; } = new()
        {
            {0x00, "Say" },
            {0x01, "Shout" },
            {0x02, "Unused" },
            {0x03, "Tell" },
            {0x04, "Party" },
            {0x05, "Linkshell (1)" },
            {0x06, "System Message" },
            {0x07, "Area Announcements" },
            {0x08, "Emote Message" },
            {0x0C, "GM Prompt" },
            {0x0D, "Say (No Name)" },
            {0x0E, "Shout (No Name)" },
            {0x0F, "Party (No Name)" },
            {0x10, "Linkshell (1) (No Name)" },
            {0x11, "Standard Message (Yellow 1)" },
            {0x12, "Standard Message (Yellow 2)" },
            {0x13, "Standard Message (Yellow 3)" },
            {0x14, "Standard Message (Yellow 4)" },
            {0x15, "Standard Message (Yellow 5)" },
            {0x16, "Standard Message (Yellow 6)" },
            {0x17, "Standard Message (Yellow 7)" },
            {0x18, "Say (Copy)" },
            {0x19, "Say (Copy)" },
            {0x1A, "Yell" },
            {0x1B, "Linkshell (2)" },
            {0x1C, "Linkshell (2) (No Name)" },
            {0x1D, "Basic System Messages" },
            {0x1E, "Linkshell (3)" },
            {0x1F, "Linkshell (3) (No Name)" },
            {0x20, "Standard Message (Yellow 7)" },
            {0x21, "Unity" },
            {0x22, "Assist (J)" },
            {0x23, "Assist (E)" },
        };
        public static List<Field> YellInfo { get; } =
        [
            new(){ Name = "Zone",               StartByte = 0x06, Type = DataType.uint16_,                              Description = "Additional Data" },
        ];
        public static List<Field> AssistInfo { get; } =
        [
            new(){ Name = "Mastery Rank",       StartByte = 0x06, Type = DataType.uint8_,                               Description = "Additional Data" },
            new(){ Name = "Mentor Status",      StartByte = 0x07, Type = DataType.uint8_,                               Description = "Additional Data" },
        ];
        public static List<Field> DataInfo { get; } =
        [
            new(){ Name = "Data",               StartByte = 0x06, Type = DataType.uint16_,                              Description = "Additional Data" },
        ];

        //Chat Message
        public static List<Field> Packet { get; } =
        [
            new(){ Name = "ID",                 StartByte = 0x00, Type = DataType.bit_,      Bits = 9,                   Description = "Chat Message" },
            new(){ Name = "Size",               StartByte = 0x01, Type = DataType.bit_,      Bits = 7,   StartBit = 1,   Description = "Packet Size" },
            new(){ Name = "Sync",               StartByte = 0x02, Type = DataType.uint16_,                               Description = "Packet Sync" },
            new(){ Name = "Kind",               StartByte = 0x04, Type = DataType.uint8_,                                Description = "The message type" },
            new(){ Name = "Attribute",          StartByte = 0x05, Type = DataType.uint8_,                                Description = "Message attributes" },
            new(){ Name = "Sender Name",        StartByte = 0x08, Type = DataType.array_15,                              Description = "Name of the Sender" },
            new(){ Name = "Message",            StartByte = 0x17, Type = DataType.array_150,                             Description = "Message Body" },
        ];
    }
}