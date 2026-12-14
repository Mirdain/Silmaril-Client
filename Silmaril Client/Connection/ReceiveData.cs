using Silmaril_Client.Core;
using Silmaril_Client.Model.Applicaiton;
using System.Diagnostics;
using System.Text;
using System.Threading.Channels;

namespace Silmaril_Client.Connection;

internal class ReceiveData
{
    private static readonly UTF8Encoding Encoding = new(encoderShouldEmitUTF8Identifier: false);

    // Receive data from Silmaril
    public static async Task FromServer(Session clientData)
    {
        if (clientData.Stream is null) return;
        CancellationToken ct = default;

        // 1. Define the options (drop if que is beyond 50 messages)
        BoundedChannelOptions options = new(capacity: 50)
        {
            // Drop the oldest item when full
            FullMode = BoundedChannelFullMode.DropOldest,
            SingleWriter = true,
            SingleReader = true
        };

        // 2. Pass the options into Channel.CreateBounded<T>()
        Channel<string> messageQueue = Channel.CreateBounded<string>(options);

        // 3. Start the consumer loop to process messages sequentially
        Task consumerTask = ProcessMessages(messageQueue.Reader, ct);

        using StreamReader reader = new(clientData.Stream, Encoding, detectEncodingFromByteOrderMarks: false, leaveOpen: true);

        try
        {
            while (!ct.IsCancellationRequested && clientData.Connected)
            {
                string? response = await reader.ReadLineAsync(ct);

                // Non-blocking write to the queue; immediately loops back to ReadLineAsync
                if (response is not null) { messageQueue.Writer.TryWrite(response); }

                // Graceful disconnect (FIN packet received)
                else { break; }
            }
        }
        // Expected during normal shutdown/disconnect
        catch (OperationCanceledException) { }
        //Log Your errors 
        catch (Exception e) { Debug.WriteLine($"Your debug message here: {e.Message}"); }
        finally
        {
            // 3. Signal the consumer that no more messages will arrive, then wait for remaining items to finish
            messageQueue.Writer.TryComplete();
            await consumerTask;
            clientData.Stream?.Close();
            clientData.Connected = false;
        }
    }
    private static async Task ProcessMessages(ChannelReader<string> reader, CancellationToken ct)
    {
        try
        {
            // Pass CancellationToken.None if you want queued messages to finish draining on disconnect
            await foreach (string response in reader.ReadAllAsync(ct))
            {
                // This is ran synchrounously to avoid you having to having to do multi-threading as a simple example.
                try { ProcessData.Run(response); }
                //Log Your errors 
                catch (Exception e) when (e is not OperationCanceledException) { Debug.WriteLine($"Your debug message here: {e.Message}"); }
            }
        }
        // Expected on cancellation
        catch (OperationCanceledException) { }
    }
}