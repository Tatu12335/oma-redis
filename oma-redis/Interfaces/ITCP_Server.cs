using System.Net.Sockets;

namespace oma_redis.Interfaces
{
    public interface ITCP_Server
    {
        public void StartServer(int port);
        public Task AcceptConnections(CancellationToken cancellationToken);

    }
}
