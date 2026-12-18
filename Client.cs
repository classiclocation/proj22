using System.Net.Sockets;

static class Client
{
    public static void Run()
    {
        try
        {
            using var client = new TcpClient("127.0.0.1", 5000);
            using var stream = client.GetStream();
            using var reader = new StreamReader(stream);
            using var writer = new StreamWriter(stream) { AutoFlush = true };

            Console.WriteLine("Enter part name or model list to see all parts or exit to quit");
            while (true)
            {
                Console.Write("> ");
                var input = Console.ReadLine();
                if (input == null) break;

                writer.WriteLine(input);
                var reply = reader.ReadLine();
                if (reply == null) break;

                Console.WriteLine(reply.Replace(" | ", Environment.NewLine));
                if (reply == "Goodbye") break;
            }
        }
        catch (SocketException)
        {
            Console.WriteLine("Cannot connect Start server first");
        }
        catch (IOException)
        {
            Console.WriteLine("Connection lost");
        }
    }
}
