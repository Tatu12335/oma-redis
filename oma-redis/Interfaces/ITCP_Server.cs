using System.Net.Sockets;

namespace Server.Interfaces
{
    public interface ITCP_Server
    {
        public void StartServer(int port);
        public Task AcceptConnections(CancellationToken cancellationToken);

    }
}
