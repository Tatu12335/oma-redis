namespace oma_redis.Interfaces
{
    public interface IAOFWriter
    {
        public int GetLengthOfBulkString(string value);
        public Task AssembleBulkStringAsync(string value, string key, CancellationToken cancellationToken);
        public Task WriteBytesAsync(byte[] bytes, CancellationToken cancellationToken);
    }
}
