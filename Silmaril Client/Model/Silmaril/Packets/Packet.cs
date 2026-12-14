using CommunityToolkit.Mvvm.ComponentModel;
using Silmaril_Client.Model.Silmaril.Packets.Data;
using Silmaril_Client.Model.Silmaril.Packets.Tools;

namespace Silmaril_Client.Model.Silmaril.Packets;

public enum DataType
{
    bit_,
    uint8_,
    uint16_,
    uint32_,
    uint64_,
    uint128_,
    int8_,
    int16_,
    int32_,
    int64_,
    int128_,
    float_,
    char_,
    char16_,
    char24_,
    char64_,
    char128_,
    array_15,
    array_16,
    array_40,
    array_128,
    array_150,
    array_256,
}
public enum PacketDirection
{
    Outgoing,
    Incoming,
}
public partial class Packet : ObservableObject
{
    [ObservableProperty] public partial bool Blocked { get; set; }
    [ObservableProperty] public partial bool Generated { get; set; }
    [ObservableProperty] public partial int ID { get; set; }
    [ObservableProperty] public partial int SyncID { get; set; }
    [ObservableProperty] public partial string Display { get; set; } = string.Empty;
    [ObservableProperty] public partial string DisplayOriginal { get; set; } = string.Empty;
    [ObservableProperty] public partial string DisplayModified { get; set; } = string.Empty;
    [ObservableProperty] public partial PacketDirection Direction { get; set; }
    [ObservableProperty] public partial byte[] RawPacket { get; set; } = [];
    [ObservableProperty] public partial byte[]? Modified { get; set; }
    [ObservableProperty] public partial DateTime Time { get; set; }
    [ObservableProperty] public partial List<Field> Data { get; set; } = [];

    // Deep Copy of Packet
    public void CopyTo(Packet target)
    {
        target.Blocked = Blocked;
        target.Generated = Generated;
        target.ID = ID;
        target.SyncID = SyncID;
        target.Direction = Direction;
        target.Modified = Modified;
        target.RawPacket = [.. RawPacket];
        target.Time = Time;
        target.Data = [.. Data.Select(x => x.Clone())];
    }

    // Replicate the Packet and clear out the Sync ID and rebuild it
    public Packet Clone()
    {
        Packet newPacket = (Packet)MemberwiseClone();
        newPacket.RawPacket = [.. RawPacket];
        newPacket.Data = [.. Data.Select(x => x.Clone())];
        newPacket.Set("Sync", 0);
        newPacket.Update(null);
        return newPacket;
    }

    // Updates a Field specified with the value provided
    public void Set(string name, object value)
    {
        Field? field = Data.FirstOrDefault(x => x.Name == name);
        if (field is null) { return; }

        //Bit Packed not supported
        if (field.Type == DataType.bit_) { return; }

        //Convert to a number if the destination is not a string
        if (value is string str && !PacketTools.IsString(field.Type)) { value = int.Parse(str); }
        byte[] bytes = PacketTools.GetBytes(field.Type, value);

        //Copy the array to the packet field given the data type
        Array.Copy(bytes, 0, RawPacket, field.StartByte, PacketTools.GetSize(field.Type));
    }

    // Packs a value into a target container at a specific offset
    private static ushort PackBits(int current, int value, int offset, int length)
    {
        // Create a bitmask for the required number of bits
        int mask = (1 << length) - 1;

        // Isolate the relevant bits of the int and shift them to match the target offset
        int insertBits = (value & mask) << offset;

        // Clear the same bit-range in the existing short to avoid overlapping conflicts
        int clearMask = ~(mask << offset);
        int cleanedShort = current & clearMask;

        // Combine them and cast back to short
        return (ushort)(cleanedShort | insertBits);
    }

    // Packs the Field value
    private void PackByte(string name, int value)
    {
        Field? field = Data.FirstOrDefault(x => x.Name == name);
        if (field is null) { return; }
        if (field.Type != DataType.bit_) { return; }
        int size = field.Bits;
        int offset = field.StartByte * 8 + field.StartBit;
        int byteOffset = size < 8 && field.StartBit != 0 ? -1 : 0;
        int oldValue = BitConverter.ToUInt16(RawPacket, field.StartByte + byteOffset);
        int newValue = PackBits(oldValue, value, offset, size);
        byte[] bytes = BitConverter.GetBytes(newValue);
        Array.Copy(bytes, RawPacket, 2);
    }

    // Build a new packet
    public static Packet Build(PacketDirection direction, int id)
    {
        Packet packet = new()
        {
            Direction = direction,
            ID = id,
            Time = DateTime.UtcNow,
        };
        Dictionary<int, List<Field>> packets;
        if (direction == PacketDirection.Outgoing) { packets = Built.OutgoingPackets; }
        else { packets = Built.IncomingPackets; }
        if (packets.TryGetValue(id, out List<Field>? packetFormat)) { packet.Data = [.. packetFormat.Select(x => x.Clone())]; }
        Field lastField = packet.Data.Last();
        int size = lastField.StartByte + PacketTools.GetSize(lastField.Type);
        packet.RawPacket = new byte[size];
        packet.PackByte("ID", id);
        packet.PackByte("Size", size / 4);
        return packet;
    }
}
public partial class Packets : ObservableObject
{
    [ObservableProperty] public partial bool FilterOutgoing { get; set; }
    [ObservableProperty] public partial bool FilterIncoming { get; set; }
    [ObservableProperty] public partial int SyncID { get; set; }
}
public class Field
{
    public string LookUp { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Value { get; set; } = string.Empty;
    public string Raw { get; set; } = string.Empty;
    public int Bits { get; set; }
    public int Index { get; set; }
    public int StartByte { get; set; }
    public int StartBit { get; set; }
    public DataType Type { get; set; }
    public Field Clone() { return (Field)MemberwiseClone(); }
}