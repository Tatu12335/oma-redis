namespace Server.Interfaces
{
    public interface IAOFWriter
    {
        public Task WriteBytesAsync(byte[] bytes, CancellationToken cancellationToken);
    }
}
