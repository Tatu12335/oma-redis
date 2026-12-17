namespace oma_redis.Interfaces
{
    public interface ITCP_Server
    {
        public Task StartServerAsync(int port);

    }
}
