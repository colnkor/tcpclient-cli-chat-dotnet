using System.Net.Sockets;

namespace SocketsServer
{
    internal class Client
    {
        private readonly TcpClient _client;
        private readonly string _username;
        public Client(string username) 
        {
            _client = new TcpClient("localhost", 5777);
            _username = username;
        }

        public async Task Remain()
        {
            using (var stream = _client.GetStream())
            {
                _ = Task.Run(() => ReceiveMessagesAsync(stream));
                await SendMessages(stream);
            }

        }

        private async Task ReceiveMessagesAsync(NetworkStream networkStream)
        {
            using (var reader = new StreamReader(networkStream))
            {
                while (_client.Connected)
                {
                    try
                    {
                        string? msg = await reader.ReadLineAsync();
                        if (msg == null) break;

                        Console.WriteLine(msg);
                    }
                    catch (Exception e)
                    {
                        Console.WriteLine("Receive");
                        Console.WriteLine(e.Message);
                        break;
                    }
                }
            }
        }

        private async Task SendMessages(NetworkStream networkStream)
        {
            using (var writer = new StreamWriter(networkStream) { AutoFlush = true })
            {
                while (_client.Connected)
                {
                    string? msg = Console.ReadLine();
                    if (String.IsNullOrWhiteSpace(msg)) continue;

                    try
                    {
                        await writer.WriteLineAsync($"[{_username}] {msg}");
                    } catch (Exception e)
                    {
                        Console.WriteLine("Send");
                        Console.WriteLine(e.Message);
                        break;
                    }
                }
            }
        }

        ~Client()
        {
            _client.Close();
        }
    }
}
