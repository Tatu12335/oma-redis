using Server.Interfaces;
using Server.Services.Persistance;
using System.Net;
using System.Net.Sockets;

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
        private readonly CommandProcessor _commandProcessor;
        public TCP_Server(IAOFWriter aofWriter, AOFReader aofReader, CommandProcessor commandProcessor)
        {
            this._aofWriter = aofWriter;
            this._aofReader = aofReader;
            this._commandProcessor = commandProcessor;
        }

        public void StartServer(int port)
        {
            tcpSocket.Bind(new IPEndPoint(IPAddress.Loopback, port));
            tcpSocket.Listen(128);
        }

        public async Task AcceptConnectionsAsync(CancellationToken cancellationToken)
        {
            byte[] receivedBytes = new byte[1024];
            MemoryStream memoryStream = new MemoryStream();
            memoryStream.Position = 0;

            while (!cancellationToken.IsCancellationRequested)
            {
                using (var clientSocket = await tcpSocket.AcceptAsync(cancellationToken))
                {
                    int receivedCount = clientSocket.Receive(receivedBytes, SocketFlags.None);
                    memoryStream.Write(receivedBytes, 0, receivedCount);
                }

            }
            tcpSocket.Dispose();
        }

    }
}
