using Silmaril_Client.Model.Applicaiton;
using System.Net.Sockets;

namespace Silmaril_Client.Connection;

public class ServerConnect
{
    public static async Task Run()
    {
        Session connection = Instance.Session;
        try
        {
            connection.Stream = null;
            connection.TCPSession = new();
            await connection.TCPSession.ConnectAsync(connection.Host, connection.Port);
            connection.Stream = connection.TCPSession.GetStream();

            Console.WriteLine($"Connected to {connection.Host}:{connection.Port}");
            connection.Connected = true;

            // Fire and forget - start your receive loops to process updates
            _ = Task.Run(() => ReceiveData.FromServer(connection));
        }
        catch (SocketException ex) { Console.WriteLine($"Connection failed: {ex.Message}"); connection.Connected = false; }
    }
}