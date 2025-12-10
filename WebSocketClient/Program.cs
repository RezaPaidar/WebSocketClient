using Microsoft.AspNetCore.SignalR.Client;

Console.WriteLine("=== SIGNALR CLIENT STARTING ===");

string telegramId = "TG1_7126";
string hubUrl = $"https://localhost:7194/realtime?TelegramId={telegramId}";

var connection = new HubConnectionBuilder()
    .WithUrl(hubUrl)
    .WithAutomaticReconnect(new[]
    {
        TimeSpan.Zero,                // First reconnect attempt immediately
        TimeSpan.FromSeconds(2),
        TimeSpan.FromSeconds(5),
        TimeSpan.FromSeconds(10)
    })
    .Build();

connection.Reconnecting += error =>
{
    Console.ForegroundColor = ConsoleColor.Yellow;
    Console.WriteLine($"[RECONNECTING] {error?.Message}");
    Console.ResetColor();
    return Task.CompletedTask;
};

connection.Reconnected += connectionId =>
{
    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine($"[RECONNECTED] ConnectionId={connectionId}");
    Console.ResetColor();
    return Task.CompletedTask;
};

connection.Closed += async error =>
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine($"[CLOSED] {error?.Message}");
    Console.ResetColor();

    // Wait and reconnect manually if AutoReconnect exhausted
    await Task.Delay(3000);
    await StartConnectionAsync(connection);
};

// Register event listener
connection.On<long, object>("ReceiveEvent", async (eventId, payload) =>
{
    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.WriteLine($"[EVENT RECEIVED] EventId={eventId}");
    Console.ResetColor();

    Console.WriteLine($"Payload Raw: {payload}");

    // ACK
    await connection.InvokeAsync("AcknowledgeEvent", eventId);
    Console.WriteLine($"[ACK SENT] {eventId}");
});

// Optional: regular messages
connection.On<string, string>("ReceiveMessage", (from, msg) =>
{
    Console.WriteLine($"Message from {from}: {msg}");
});

// Start connection with retry logic
await StartConnectionAsync(connection);

// Keep the console alive forever
Console.WriteLine("Client is running. Waiting for server events...");
await Task.Delay(Timeout.Infinite);


static async Task StartConnectionAsync(HubConnection connection)
{
    while (true)
    {
        try
        {
            Console.WriteLine("Connecting to SignalR...");
            await connection.StartAsync();

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"Connected. ConnectionId: {connection.ConnectionId}");
            Console.ResetColor();
            break;
        }
        catch (Exception ex)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"Connection failed: {ex.Message}");
            Console.ResetColor();

            await Task.Delay(3000);
        }
    }
}
