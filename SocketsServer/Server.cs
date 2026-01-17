using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Text;

namespace SocketsServer
{
    internal class Server
    {
        List<TcpClient> clients = new();
        public async Task RunAsync()
        {
            TcpListener listener = new(IPAddress.Loopback, 5777);
            listener.Start();
            try
            {
                while (true)
                {
                    var tcpClient = await listener.AcceptTcpClientAsync();
                    clients.Add(tcpClient);
                    _ = Accept(tcpClient);
                }
            } finally
            {
                listener.Stop();
            }
        }

        async Task Accept(TcpClient client)
        {
            await Task.Yield();
            try
            {
                using var stream = client.GetStream();
                byte[] buffer = new byte[1024];

                while (client.Connected)
                {
                    int bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length);

                    if (bytesRead == 0)
                    {
                        Console.WriteLine("Клиент закрыл соединение.");
                        clients.Remove(client);
                        break;
                    }
                    string msg = UTF8Encoding.UTF8.GetString(buffer, 0, buffer.Length);
                    Console.Write(msg);

                    _ = Task.Run(() => Send(msg, client));
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            } finally
            {
                Console.WriteLine("Client disconnected.");
            }
        }

        async Task Send(string message, TcpClient? excluded = null)
        {
            foreach (var client in clients.Where(c => c.Connected && !c.Equals(excluded)))
            {
                using var stream = client.GetStream();
                using var writer = new StreamWriter(stream) { AutoFlush = true};
                try
                {
                    await writer.WriteAsync(message);
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                    clients.Remove(client);
                }

            }
        }
    }
}
