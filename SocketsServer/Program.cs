using SocketsServer;
using System.Net.Sockets;

string command = (args.Length == 0) ? "default" :  args[0];

switch (command)
{
    case "connect":
        Console.WriteLine("Enter your username");
        string? username = Console.ReadLine();

        if (String.IsNullOrWhiteSpace(username)) return;

        var client = new Client(username);
        await client.Remain();
        break;
    case "run":
        var server = new Server();
        await server.RunAsync();
        break;
    default:
        Console.WriteLine("""
            run - starts server;
            connect - connects as client to server;
            """);
        break;
}