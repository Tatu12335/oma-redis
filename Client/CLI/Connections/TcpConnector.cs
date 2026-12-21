using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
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
        public async Task SendCommand(Socket socket, byte[] buffer)
        {
            await socket.SendAsync(buffer);
        }

        public void ConnectSocket(IPEndPoint ipEndpoint)
        {
            _socket.ConnectAsync(ipEndpoint);

        }
    }
}
