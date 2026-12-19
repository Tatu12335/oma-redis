using oma_redis.Interfaces;
using System.Net;
using System.Net.Sockets;
using System.Runtime.CompilerServices;

namespace oma_redis.Services.Networking
{
    public class TCP_Server : ITCP_Server
    {
        // I will catch exceptions in the CLI layer, So the responsibilities are separated. 
        // The same will apply to accepting connections, and handling them. The CLI layer will handle exceptions,
        // and the server layer will focus on the core functionality.
        private Socket tcpSocket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
        private readonly IAOFWriter _aofWriter;
        public TCP_Server(IAOFWriter aofWriter)
        {
            this._aofWriter = aofWriter;
        }

        public void StartServer(int port)
        {
            tcpSocket.Bind(new IPEndPoint(IPAddress.Loopback, port));
            tcpSocket.Listen(128);
            Console.WriteLine(tcpSocket.IsBound);
            Console.WriteLine(tcpSocket.LocalEndPoint);
            Console.WriteLine(tcpSocket.ProtocolType);
        }

        public async Task AcceptConnections(CancellationToken cancellationToken)
        {
            byte[] recieved = new byte[1024];
            while (!cancellationToken.IsCancellationRequested)
            {
                using (var clientSocket = await tcpSocket.AcceptAsync(tcpSocket, cancellationToken))
                {
                    // Remember to not use await in the using statement, because it will dispose the clientSocket before the await is completed.
                    clientSocket.Receive(recieved, SocketFlags.None);
                }
                // this is just a temp loop for looking throught the given bytes
                for(int i = 0; i < recieved.Length; i++)
                {
                    Console.WriteLine(recieved[i] + "\t");
                }
            }
            
            tcpSocket.Dispose();
        }

    }
}
