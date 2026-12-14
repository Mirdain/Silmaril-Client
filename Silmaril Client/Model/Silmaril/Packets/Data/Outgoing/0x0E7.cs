namespace Silmaril_Client.Model.Silmaril.Packets.Data.Outgoing
{
    internal class Outgoing_0x0E7
    {
        //Requesting to logout or shutdown.
        public static List<Field> Packet { get; } =
        [
            new(){ Name = "ID",                 StartByte = 0x00, Type = DataType.bit_,      Bits = 9,                   Description = "Request Logout or Shutdown" },
            new(){ Name = "Size",               StartByte = 0x01, Type = DataType.bit_,      Bits = 7,   StartBit = 1,   Description = "Packet Size" },
            new(){ Name = "Sync",               StartByte = 0x02, Type = DataType.uint16_,                               Description = "Packet Sync" },
            new(){ Name = "Mode",               StartByte = 0x04, Type = DataType.uint16_,                               Description = "1 - Toggle, 2 - Logout, 3 - Cancel, 4 - Shutdown" },
            new(){ Name = "Kind",               StartByte = 0x06, Type = DataType.uint16_,                               Description = "1 - Logout, 2 - Shutdown" },
        ];
    }
}