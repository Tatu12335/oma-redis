namespace Protocol.RESP_Encoding
{
    public class RESPDeserializer
    {
        public ReadOnlySpan<byte> ParseBulkStringBytesAsync(byte[] data)
        {
            ReadOnlySpan<byte> span = data.AsSpan<byte>();

            for (int i = 0; i < span.Length; i++)
            {
                switch (span[i])
                {
                    case: 
                }
            }

            return null;
        }

    }
}
