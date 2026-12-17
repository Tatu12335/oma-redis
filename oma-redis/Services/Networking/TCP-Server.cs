using oma_redis.Interfaces;
using System.Net;
using System.Net.Sockets;

namespace oma_redis.Services.Networking
{
    public class TCP_Server : ITCP_Server
    {
        public async Task StartServerAsync(int port)
        {
            var socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
            socket.Bind(new IPEndPoint(IPAddress.Any, port));
            socket.Listen(10);
        }
    }
}
