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

        public Socket ConnectSocket(IPEndPoint ipEndpoint)
        {
            Socket socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
            
            socket.Bind(ipEndpoint);
            socket.Listen(128);

            return socket;
            

        }
    }
}
