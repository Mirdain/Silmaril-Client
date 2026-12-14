using CommunityToolkit.Mvvm.ComponentModel;
using System.Net.Sockets;

namespace Silmaril_Client.Model.Applicaiton;

public partial class Session : ObservableObject
{
    public TcpClient? TCPSession { get; set; }
    public NetworkStream? Stream { get; set; }
    [ObservableProperty] public partial string Host { get; set; } = "127.0.0.1"; // IP address or hostname.  Default is localhost (Current PC).
    [ObservableProperty] public partial int Port { get; set; } = 8080;
    [ObservableProperty] public partial bool Connected { get; set; }
    [ObservableProperty] public partial string Message { get; set; } = string.Empty;

}