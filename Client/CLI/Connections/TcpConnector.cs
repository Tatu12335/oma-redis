using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Client.CLI.Connections
{
    public class TcpConnector
    {
        private Socket _socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
        public IPEndPoint CreateIPEndpoint(string host, int port)
        {
            IPAddress.TryParse(host, out IPAddress ip);
            IPEndPoint ipEndpoint = new IPEndPoint(ip, port);

            return ipEndpoint;
        }
        public async Task SendAndReceive(byte[] buffer, CancellationToken cancellationToken)
        {
            byte[] bytesReceived = new byte[1024];
            await _socket.SendAsync(buffer);
           
            while (cancellationToken.IsCancellationRequested)
            {
                await _socket.ReceiveAsync(bytesReceived);
            }
            Console.WriteLine(Encoding.UTF8.GetString(bytesReceived));
        }

        public void ConnectSocket(IPEndPoint ipEndpoint)
        {
            _socket.ConnectAsync(ipEndpoint);

        }
    }
}
