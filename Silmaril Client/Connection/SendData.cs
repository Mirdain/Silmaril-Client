using Silmaril_Client.Core;
using Silmaril_Client.Model.Applicaiton;
using System.Buffers;
using System.Diagnostics;
using System.Text;

namespace Silmaril_Client.Connection;

internal class SendData
{
    private static readonly UTF8Encoding Encoding = new(encoderShouldEmitUTF8Identifier: false);
    // Send data to the server
    public static async Task ToServer(ClientCommand command, CancellationToken ct = default)
    {
        if (Instance.Session.Stream is null) { return; }
        try
        {
            string? message = Serialize.ToJson(command);
            command.Message = message;
            if (string.IsNullOrEmpty(message)) { return; }
            if (Instance.Session.Stream is { CanWrite: true } stream)
            {
                int maxByteCount = Encoding.GetMaxByteCount(message.Length + 2);
                byte[] buffer = ArrayPool<byte>.Shared.Rent(maxByteCount);
                try
                {
                    // Load the buffer
                    int bytesWritten = Encoding.GetBytes(message, buffer);
                    buffer[bytesWritten++] = (byte)'\r';
                    buffer[bytesWritten++] = (byte)'\n';

                    // Synchronous write and flush using a Span<byte>
                    await stream.WriteAsync(buffer.AsMemory(0, bytesWritten), ct);
                    await stream.FlushAsync(ct);
                }
                finally { ArrayPool<byte>.Shared.Return(buffer); }
            }
            else 
            { 
                Instance.Session.Stream.Close();
                Instance.Session.Connected = false;
            }
        }
        catch (OperationCanceledException) { }
        catch (Exception e)
        {
            //Log Your errors 
            Debug.WriteLine($"Your debug message here {e.Message}");
            Instance.Session.Stream.Close();
            Instance.Session.Connected = false;
        }
    }
}