using System.Net;
using System.Net.Sockets;

Console.Write("1 - Server, 2 - Client: ");
var choice = Console.ReadLine();

if (choice == "2")
{
    Client.Run();
    return;
}

if (choice != "1")
{
    Console.WriteLine("Choose 1 or 2.");
    return;
}

var prices = new Dictionary<string, int>
{
    ["Processor AMD Ryzen 5 5600"] = 4200,
    ["Processor Intel Core i5-12400F"] = 4900,
    ["Graphics card NVIDIA GeForce RTX 4060"] = 13500,
    ["Motherboard MSI B550-A PRO"] = 4300,
    ["RAM Kingston Fury 16 GB DDR4"] = 1600,
    ["SSD Samsung 980 1 TB"] = 2900,
    ["Power supply Chieftec 600 W"] = 2100,
    ["Case DeepCool CC560"] = 2400
};

using var server = new TcpListener(IPAddress.Loopback, 5000);
try
{
    server.Start();
    Console.WriteLine("Server running on port 5000 Press Ctrl+C to stop.");
    while (true)
    {
        var client = await server.AcceptTcpClientAsync();
        _ = HandleClient(client);
    }
}
catch (SocketException)
{
    Console.WriteLine("Server error Check port 5000");
}

async Task HandleClient(TcpClient client)
{
    using var connection = client;
    try
    {
        using var stream = client.GetStream();
        using var reader = new StreamReader(stream);
        using var writer = new StreamWriter(stream) { AutoFlush = true };

        while (await reader.ReadLineAsync() is string line)
        {
            var query = line.Trim().ToLowerInvariant();
            if (query == "exit" || query == "quit")
            {
                await writer.WriteLineAsync("Goodbye");
                break;
            }

            if (query == "cpu") query = "processor";
            if (query == "gpu") query = "graphics card";

            var results = new List<string>();
            foreach (var part in prices)
            {
                if (query == "list" || (query != "" && part.Key.ToLowerInvariant().Contains(query)))
                    results.Add($"{part.Key} - {part.Value} UAH");
            }

            if (results.Count == 0) results.Add("Part not found Type list to see all parts");
            await writer.WriteLineAsync(string.Join(" | ", results));
        }
    }
    catch (IOException)
    {
        Console.WriteLine("Client disconnected");
    }
}
