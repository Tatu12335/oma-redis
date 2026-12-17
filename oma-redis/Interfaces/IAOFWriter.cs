using oma_redis.Domain.Storage;

namespace oma_redis.Interfaces
{
    public interface IAOFWriter
    {
        public Task WriteBytesAsync(byte[] bytes, CancellationToken cancellationToken);
    }
}
