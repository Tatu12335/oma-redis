using Server.Interfaces;
using Server.Services.Persistance;
using System.Net;
using System.Net.Sockets;
using System.Runtime.CompilerServices;

namespace Server.Services.Networking
{
    public class TCP_Server : ITCP_Server
    {
        // I will catch exceptions in the CLI layer, So the responsibilities are separated. 
        // The same will apply to accepting connections, and handling them. The CLI layer will handle exceptions,
        // and the server layer will focus on the core functionality.
        private Socket tcpSocket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
        private readonly IAOFWriter _aofWriter;
        private readonly AOFReader _aofReader;
        public TCP_Server(IAOFWriter aofWriter, AOFReader aofReader)
        {
            this._aofWriter = aofWriter;
            this._aofReader = aofReader;
        }

        public void StartServer(int port)
        {
            tcpSocket.Bind(new IPEndPoint(IPAddress.Loopback, port));
            tcpSocket.Listen(128);
        }

        public async Task AcceptConnectionsAsync(CancellationToken cancellationToken)
        {
            
            byte[] recieved = new byte[1024];
            while (!cancellationToken.IsCancellationRequested)
            {
                using (var clientSocket = await tcpSocket.AcceptAsync(cancellationToken))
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
